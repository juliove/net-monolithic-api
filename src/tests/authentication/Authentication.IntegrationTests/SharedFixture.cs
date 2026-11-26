namespace Authentication.IntegrationTests
{
    using Authentication.Application;
    using Authentication.Application.IServices;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using Authentication.Infrastructure;
    using Authentication.IntegrationTests.Data;
    using DataContext;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System.Security.Claims;

    /// <summary>
    /// Shared fixture for application-layer integration tests.
    /// Initializes an isolated in-memory database (unique per fixture instance),
    /// registers infrastructure and application services, seeds test data, and
    /// configures an authenticated HTTP context for the admin user. Shared across
    /// all tests within a single test class via IClassFixture.
    /// Each fixture instance uses a random database name to guarantee isolation
    /// from other test classes running in parallel.
    /// </summary>
    public class SharedFixture
    {
        #region Properties

        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly string _databaseName;
        private bool _seeded = false;
        private readonly object _lock = new object();

        /// <summary>
        /// HTTP context accessor configured with the admin user's claims.
        /// </summary>
        public IHttpContextAccessor HttpContextAccessor;

        /// <summary>
        /// Password hasher for user password operations.
        /// </summary>
        public IPasswordHasher<UserBO> PasswordHasher { get; private set; }

        /// <summary>
        /// User repository for direct data access when needed.
        /// </summary>
        public IUserRepository UserRepository { get; private set; }

        /// <summary>
        /// Role service for testing role CRUD operations.
        /// </summary>
        public IRoleService RoleService { get; private set; }

        /// <summary>
        /// User service for testing user CRUD operations.
        /// </summary>
        public IUserService UserService { get; private set; }

        /// <summary>
        /// Person service for testing person CRUD operations.
        /// </summary>
        public IPersonService PersonService { get; private set; }

        /// <summary>
        /// Setting service for testing setting CRUD operations.
        /// </summary>
        public ISettingService SettingService { get; private set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SharedFixture"/> class.
        /// Sets up a unique in-memory database, seeds test data, resolves service
        /// instances, and configures the admin HTTP context.
        /// </summary>
        public SharedFixture()
        {
            _databaseName = $"TestDB_{Guid.NewGuid():N}";
            PasswordHasher = new PasswordHasher<UserBO>();

            var services = new ServiceCollection();

            _configuration = new ConfigurationBuilder()
                                     .SetBasePath(Directory.GetCurrentDirectory())
                                     .AddJsonFile("appsettings.test.json")
                                     .Build();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton(PasswordHasher);

            services.AddLogging();
            services.AddInfrastructure(_configuration, true)
                    .AddApplication();

            for (int i = services.Count - 1; i >= 0; i--)
            {
                if (services[i].ServiceType == typeof(DbContextOptions<ContextDB>) ||
                    services[i].ServiceType == typeof(ContextDB))
                {
                    services.RemoveAt(i);
                }
            }

            services.AddDbContext<ContextDB>(options =>
            {
                options.UseInMemoryDatabase(_databaseName);
            });

            _serviceProvider = services.BuildServiceProvider();

            HttpContextAccessor = _serviceProvider.GetRequiredService<IHttpContextAccessor>();

            var context = _serviceProvider.GetRequiredService<ContextDB>();

            lock (_lock)
            {
                if (!_seeded)
                {
                    MemorySeed.Seed(context, PasswordHasher)
                        .GetAwaiter().GetResult();
                    _seeded = true;
                }
            }

            UserRepository = _serviceProvider.GetRequiredService<IUserRepository>();

            RoleService = _serviceProvider.GetRequiredService<IRoleService>();
            UserService = _serviceProvider.GetRequiredService<IUserService>();
            PersonService = _serviceProvider.GetRequiredService<IPersonService>();
            SettingService = _serviceProvider.GetRequiredService<ISettingService>();

            SetAdminHttpContext();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Configures the HTTP context with admin user claims for authenticated
        /// service calls throughout the test session.
        /// </summary>
        private void SetAdminHttpContext()
        {
            if (HttpContextAccessor == null)
            {
                throw new InvalidOperationException("HttpContextAccessor is not initialized.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, TestData.AdminUser.Id.ToString()),
                new Claim(ClaimTypes.Email, TestData.AdminUser.Email!),
                new Claim(ClaimTypes.Name, TestData.AdminUser.Email!),
                new Claim(ClaimTypes.Actor, "user")
            };

            var identity = new ClaimsIdentity(claims, "Bearer");
            var principal = new ClaimsPrincipal(identity);

            var httpContext = new DefaultHttpContext
            {
                User = principal
            };

            HttpContextAccessor.HttpContext = httpContext;
        }

        #endregion
    }
}
