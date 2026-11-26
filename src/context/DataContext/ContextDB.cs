namespace DataContext
{
    using System.Reflection;
    using Authentication.Domain.Entities;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Action = Authentication.Domain.Entities.Action;
    using Rule = Authentication.Domain.Entities.Rule;

    /// <summary>
    /// DB Context.
    /// </summary>
    public partial class ContextDB : Auditable
    {
        #region Constructor

        public ContextDB(DbContextOptions<ContextDB> options, IHttpContextAccessor httpContextAccessor)
         : base(options, new Assembly[] { typeof(ContextDB).GetTypeInfo().Assembly }, httpContextAccessor)
        {
            this.ChangeTracker.LazyLoadingEnabled = false;
        }

        public ContextDB(DbContextOptions<ContextDB> options)
        : base(options, new Assembly[] { typeof(ContextDB).GetTypeInfo().Assembly })
        {
            this.ChangeTracker.LazyLoadingEnabled = false;
        }

        #endregion

        #region Attributes

        // Authentication entities (custom, not Identity defaults)
        public DbSet<Person> Person { get; set; }
        public DbSet<UserApp> UserApp { get; set; }
        public DbSet<UserClaim> UserClaimApp { get; set; }
        public DbSet<RuleAction> RuleAction { get; set; }
        public DbSet<Action> Action { get; set; }
        public DbSet<Rule> Rule { get; set; }
        public DbSet<Setting> Setting { get; set; }

        // Identity tables for UserBO are in base class (AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims, AspNetUserLogins, AspNetUserTokens, AspNetRoleClaims)
        // Accessible via base.Users, base.Roles, base.UserRoles, base.UserClaims, base.UserLogins, base.UserTokens, base.RoleClaims

        #endregion

        #region Methods

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UserClaim for UserApp (custom entity, not IdentityUserClaim)
            modelBuilder.Entity<UserClaim>(b =>
            {
                b.ToTable("UserClaim");
                b.HasKey(uc => uc.Id);
                b.Property(uc => uc.UserId).IsRequired();
                b.Property(uc => uc.ClaimType).HasMaxLength(256).IsRequired();
                b.Property(uc => uc.ClaimValue).HasMaxLength(256).IsRequired();
            });

            // UserBO configuration (maps to AspNetUsers via IdentityDbContext)
            modelBuilder.Entity<UserBO>(b =>
            {
                b.ToTable("AspNetUsers");
                b.Property(u => u.UserName).HasMaxLength(100);
                b.Property(u => u.Email).HasMaxLength(100);
                b.Property(u => u.PasswordHash).IsRequired();
                b.Property(u => u.Avatar).HasMaxLength(500);
                b.Property(u => u.RefreshToken).HasMaxLength(500);
            });

            // Role configuration (maps to AspNetRoles via IdentityDbContext)
            modelBuilder.Entity<Role>(b =>
            {
                b.ToTable("AspNetRoles");
                b.Property(r => r.Name).HasMaxLength(256);
                b.Property(r => r.Code).HasMaxLength(50).IsRequired();
                b.Property(r => r.NormalizedName).HasMaxLength(256);
                b.Property(r => r.ConcurrencyStamp).IsConcurrencyToken();
            });

            // Configure Identity tables to use standard names - only ignore the ones not used
            modelBuilder.Entity<IdentityUserLogin<Guid>>(b =>
            {
                b.ToTable("AspNetUserLogins");
            });

            modelBuilder.Entity<IdentityUserToken<Guid>>(b =>
            {
                b.ToTable("AspNetUserTokens");
            });

            modelBuilder.Entity<IdentityRoleClaim<Guid>>(b =>
            {
                b.ToTable("AspNetRoleClaims");
            });

            modelBuilder.Entity<IdentityUserClaim<Guid>>(b =>
            {
                b.ToTable("AspNetUserClaims");
            });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseLazyLoadingProxies(false);
            }
        }

        #endregion
    }
}