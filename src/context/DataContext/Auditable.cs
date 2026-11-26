namespace DataContext
{
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Reflection;
    using System.Security.Claims;
    using Authentication.Domain.Entities;
    using Core.Domain.IEntities;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.ChangeTracking;

    /// <summary>
    /// Auditable base DbContext that automatically sets audit fields (CreatedBy, CreatedAt, UpdatedBy, UpdatedAt)
    /// on entities implementing <see cref="IAuditableEntity"/> and handles database exception mapping.
    /// Inherits from IdentityDbContext to provide ASP.NET Core Identity support for UserBO/Role.
    /// </summary>
    public class Auditable : IdentityDbContext
        <
         UserBO,
         Role,
         Guid,
         IdentityUserClaim<Guid>,
         IdentityUserRole<Guid>,
         IdentityUserLogin<Guid>,
         IdentityRoleClaim<Guid>,
         IdentityUserToken<Guid>
         >
    {
        #region Fields

        private readonly Assembly[] _assemblies;
        protected readonly IHttpContextAccessor? _httpContextAccessor;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Auditable"/> class.
        /// </summary>
        /// <param name="options">Database context options.</param>
        /// <param name="assemblies">Assemblies containing entity configurations.</param>
        /// <param name="httpContextAccessor">HTTP context accessor to resolve the current authenticated user (optional for design-time).</param>
        public Auditable(DbContextOptions options, Assembly[] assemblies, IHttpContextAccessor? httpContextAccessor = null)
            : base(options)
        {
            _assemblies = assemblies;
            _httpContextAccessor = httpContextAccessor;
        }

        #endregion

        #region SaveChanges

        /// <summary>
        /// Saves all changes asynchronously, applying audit trail and mapping database exceptions to <see cref="ValidationException"/>.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Number of state entries written to the database.</returns>
        /// <exception cref="ValidationException">Thrown when a constraint violation, FK error, or other database error occurs.</exception>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AuditEntities();

            try
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message?.Contains("DELETE", StringComparison.OrdinalIgnoreCase) == true)
            {
                throw new ValidationException("DeleteException");
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message?.Contains("DUPLICATE", StringComparison.OrdinalIgnoreCase) == true)
            {
                var duplicateField = ExtractDuplicateField(ex.InnerException.Message);
                throw new ValidationException("DuplicateException" + duplicateField);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx)
            {
                var firstError = sqlEx.Errors.Cast<SqlError>().First();

                if (firstError.Number == 547)
                {
                    var deletedEntry = ChangeTracker.Entries()
                        .FirstOrDefault(e => e.State == EntityState.Deleted);

                    if (deletedEntry != null)
                    {
                        var name = deletedEntry.Entity.GetType().Name;
                        throw new ValidationException($"{name}HasAssociatedRecords");
                    }

                    var table = ExtractTargetTable(firstError.Message);
                    var constraint = ExtractConstraintName(firstError.Message);
                    throw new ValidationException($"ReferencedNotFound_{table}_{constraint}");
                }

                throw new ValidationException(firstError.Message);
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        #endregion

        #region Protected Methods

        /// <summary>
        /// Configures the entity models by applying configurations from the assembly and the Identity base.
        /// </summary>
        /// <param name="modelBuilder">Model builder instance.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextDB).Assembly);
        }

        /// <summary>
        /// Applies audit trail to tracked entities and resolves the current authenticated user.
        /// </summary>
        protected void AuditEntities()
        {
            var userEmail = ResolveCurrentUserEmail();
            ApplyAuditTrail(userEmail);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Resolves the current user's email from the HTTP context claims, validates the user still exists
        /// in the database, and caches the result for the duration of the request.
        /// </summary>
        /// <returns>The user email if authenticated and found; otherwise <c>null</c>.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the user referenced in the token no longer exists.</exception>
        private string? ResolveCurrentUserEmail()
        {
            if (_httpContextAccessor?.HttpContext == null)
                return null;

            if (_httpContextAccessor.HttpContext.Items["CurrentUserEmail"] is string cachedEmail)
                return cachedEmail;

            var email = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Email)
                         ?? _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrWhiteSpace(email))
                return null;

            var userExists = this.Users.Any(u => u.Email == email);
            if (!userExists)
                throw new InvalidOperationException("The token is not valid to add or update because the user encrypted in the token does not exist. You must authenticate again.");

            _httpContextAccessor.HttpContext.Items["CurrentUserEmail"] = email;
            return email;
        }

        /// <summary>
        /// Sets audit fields for all tracked <see cref="IAuditableEntity"/> instances.
        /// For added entities sets <c>CreatedBy</c> and <c>CreatedAt</c>.
        /// For modified entities sets <c>UpdatedBy</c> and <c>UpdatedAt</c>, and prevents overwriting creation fields.
        /// Rolls back the entity state to <see cref="EntityState.Unchanged"/> if only audit fields were modified.
        /// </summary>
        /// <param name="userEmail">Email of the authenticated user, or <c>null</c> if unauthenticated.</param>
        private void ApplyAuditTrail(string? userEmail)
        {
            if (userEmail == null)
                return;

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is not IAuditableEntity auditable)
                    continue;

                if (entry.State == EntityState.Added)
                {
                    auditable.CreatedBy = userEmail!;
                    auditable.CreatedAt = DateTime.UtcNow;
                    continue;
                }

                if (entry.State == EntityState.Modified)
                {
                    auditable.UpdatedBy = userEmail!;
                    auditable.UpdatedAt = DateTime.UtcNow;

                    entry.Property("CreatedBy").IsModified = false;
                    entry.Property("CreatedAt").IsModified = false;

                    var hasRealChanges = entry.Properties
                        .Any(p => p.IsModified &&
                                  p.Metadata.Name != "CreatedBy" &&
                                  p.Metadata.Name != "CreatedAt" &&
                                  p.Metadata.Name != "UpdatedBy" &&
                                  p.Metadata.Name != "UpdatedAt");

                    if (!hasRealChanges)
                    {
                        entry.State = EntityState.Unchanged;
                    }
                    continue;
                }
            }
        }

        /// <summary>
        /// Extracts the duplicated field name from a unique index violation message.
        /// </summary>
        /// <param name="message">The database error message containing the index name.</param>
        /// <returns>The duplicated field name, or empty string if parsing fails.</returns>
        private static string ExtractDuplicateField(string message)
        {
            try
            {
                var ixStart = message.IndexOf("IX", StringComparison.Ordinal);
                if (ixStart < 0) return string.Empty;

                var endMarker = message.IndexOf("'.", ixStart, StringComparison.Ordinal);
                if (endMarker < 0) return string.Empty;

                var indexName = message.Substring(ixStart, endMarker - ixStart);
                var parts = indexName.Split('_');
                return parts.Length >= 3 ? parts[2] : indexName;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Extracts the constraint name from a SQL Server FK violation message.
        /// </summary>
        /// <param name="message">The SQL Server error message containing the constraint name.</param>
        /// <returns>The constraint name, or empty string if parsing fails.</returns>
        private static string ExtractConstraintName(string message)
        {
            try
            {
                var start = message.IndexOf("constraint \"", StringComparison.Ordinal);
                if (start < 0) return string.Empty;
                start += 12;
                var end = message.IndexOf("\"", start, StringComparison.Ordinal);
                return end > start ? message.Substring(start, end - start) : string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Extracts the target table name from a SQL Server FK violation message.
        /// </summary>
        /// <param name="message">The SQL Server error message containing the table name.</param>
        /// <returns>The target table name, or empty string if parsing fails.</returns>
        private static string ExtractTargetTable(string message)
        {
            try
            {
                var start = message.IndexOf("table \"", StringComparison.Ordinal);
                if (start < 0) return string.Empty;
                start += 7;
                var end = message.IndexOf("\"", start, StringComparison.Ordinal);
                return end > start ? message.Substring(start, end - start) : string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        #endregion
    }
}