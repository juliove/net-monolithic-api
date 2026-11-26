namespace Authentication.IntegrationTests.Presentation
{
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Configuration;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.EntityFrameworkCore;
    using System.Linq;
    using System.Security.Claims;
    using Authentication.Domain.Entities;
    using Authentication.IntegrationTests;
    using Authentication.IntegrationTests.Data;
    using DataContext;
    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// Custom web application factory for configuring the Presentation services and database.
    /// Manages the creation and configuration of the test web host for Authentication integration tests.
    /// Ensures isolated in-memory databases and proper seeding for each test class.
    /// 
    /// Each factory instance uses a unique database name to guarantee isolation
    /// from other test classes running in parallel.
    /// </summary>
    public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
    {
        #region Attributes

        /// <summary>
        /// Unique database name for this factory instance to isolate it from other test classes.
        /// </summary>
        private readonly string _databaseName;

        /// <summary>
        /// Flag to track whether the database has been seeded.
        /// </summary>
        private bool _seeded = false;

        /// <summary>
        /// Lock object for thread-safe seeding operations.
        /// </summary>
        private readonly object _lock = new object();

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomWebApplicationFactory{TStartup}"/> class
        /// with a random database name for test isolation.
        /// </summary>
        public CustomWebApplicationFactory()
        {
            _databaseName = $"TestDB_{Guid.NewGuid():N}";
        }

        #endregion

        #region Publics Methods

        /// <summary>
        /// Hook method for additional test-specific configuration.
        /// This method is called after the web host is configured.
        /// Override in derived classes to customize the configuration without adding services.
        /// </summary>
        /// <param name="builder">The web host builder</param>
        public virtual void CustomConfigureServices(IWebHostBuilder builder)
        {
            // Override in derived classes if additional configuration is needed
        }

        /// <summary>
        /// Seed the in-memory database with test data.
        /// Call this method before making any requests to ensure test data is available.
        /// This method is thread-safe and ensures seeding happens only once per factory instance.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown if seeding fails or validation fails</exception>
        public void SeedDatabase()
        {
            lock (_lock)
            {
                if (!_seeded)
                {
                    try
                    {
                        using (var scope = this.Services.CreateScope())
                        {
                            var context = scope.ServiceProvider.GetRequiredService<ContextDB>();
                            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserBO>>();
                            var httpContextAccessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();

                            MemorySeed.Seed(context, passwordHasher)
                                .GetAwaiter().GetResult();

                            SetAdminHttpContext(httpContextAccessor);

                            ValidateSeedData(context);
                            _seeded = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(
                            "Error seeding test database. See inner exception for details.", ex);
                    }
                }
            }
        }

        #endregion

        #region Protected Methods

        /// <summary>
        /// Configure the web host.
        /// This method is called to configure the web host before the tests are run.
        /// </summary>
        /// <param name="builder">The web host builder.</param>
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var path = Directory.GetCurrentDirectory();
            var testConfigPath = Path.Combine(path, "appsettings.test.json");

            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                config.AddJsonFile(testConfigPath, optional: true, reloadOnChange: true);
            });

            builder.ConfigureServices(services =>
            {
                services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

                ConfigureTestServices(services);
            });

            CustomConfigureServices(builder);
        }

        /// <summary>
        /// Configures additional services for test environment.
        /// Replaces the InMemory database with a uniquely-named instance per factory
        /// to prevent cross-test-class contamination via the global InMemory store.
        /// </summary>
        /// <param name="services">The service collection being configured</param>
        protected virtual void ConfigureTestServices(IServiceCollection services)
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ContextDB>));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ContextDB>(options =>
                options.UseInMemoryDatabase(_databaseName));
        }

        /// <summary>
        /// Configures the HTTP context with admin user claims for authenticated
        /// service calls during seeding.
        /// </summary>
        /// <param name="httpContextAccessor">The HTTP context accessor to configure</param>
        private static void SetAdminHttpContext(IHttpContextAccessor httpContextAccessor)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, TestData.AdminUserId.ToString()),
                new Claim(ClaimTypes.Email, "test@hexasystems.com"),
                new Claim(ClaimTypes.Name, "test@hexasystems.com"),
                new Claim(ClaimTypes.Actor, "user")
            };

            var identity = new ClaimsIdentity(claims, "Bearer");
            var principal = new ClaimsPrincipal(identity);

            var httpContext = new DefaultHttpContext
            {
                User = principal
            };

            httpContextAccessor.HttpContext = httpContext;
        }

        /// <summary>
        /// Validates that the database was properly seeded with required test data.
        /// </summary>
        /// <param name="context">The database context</param>
        /// <exception cref="InvalidOperationException">Thrown if validation fails</exception>
        private void ValidateSeedData(ContextDB context)
        {
            try
            {
                var userCount = context.Set<UserBO>().Count();

                if (userCount == 0)
                    throw new InvalidOperationException("No users were seeded. Seeding failed!");
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error validating seeded data: {ex.Message}", ex);
            }
        }

        #endregion
    }
}