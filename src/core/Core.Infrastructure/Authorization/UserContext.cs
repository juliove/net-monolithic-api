namespace Core.Infrastructure.Authorization
{
    using Microsoft.AspNetCore.Http;
    using System.Security.Claims;

    /// <summary>
    /// Provides an implementation of <see cref="IUserContext"/> to access current user information.
    /// </summary>
    public class UserContext : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserContext"/> class.
        /// </summary>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        public UserContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

            var user = _httpContextAccessor.HttpContext?.User;

            // Default values if no user is authenticated or claims are missing
            UserId = Guid.Empty;
            UserType = string.Empty;
            IsBackOfficeUser = false;
            IsAppUser = false;
            Permissions = new List<string>();

            if (user?.Identity?.IsAuthenticated == true)
            {
                // Try to get UserId from NameIdentifier claim
                var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var id))
                {
                    UserId = id;
                }

                // Get UserType from custom claim
                var userTypeClaim = user.FindFirst(Core.Domain.Constants.CustomClaimTypes.UserType);
                if (userTypeClaim != null)
                {
                    UserType = userTypeClaim.Value;
                    IsBackOfficeUser = userTypeClaim.Value == "BO";
                    IsAppUser = userTypeClaim.Value == "APP";
                }

                // Get permissions for Back Office users
                if (IsBackOfficeUser)
                {
                    Permissions = user.FindAll(Core.Domain.Constants.CustomClaimTypes.Permission)
                                      .Select(c => c.Value)
                                      .ToList();
                }
            }
        }

        /// <inheritdoc/>
        public Guid UserId { get; }

        /// <inheritdoc/>
        public string UserType { get; } = string.Empty;

        /// <inheritdoc/>
        public bool IsBackOfficeUser { get; }

        /// <inheritdoc/>
        public bool IsAppUser { get; }

        /// <inheritdoc/>
        public IReadOnlyList<string> Permissions { get; }

        /// <inheritdoc/>
        public bool HasPermission(string permission)
        {
            if (!IsBackOfficeUser) return false;

            return Permissions.Contains(permission);
        }
    }
}