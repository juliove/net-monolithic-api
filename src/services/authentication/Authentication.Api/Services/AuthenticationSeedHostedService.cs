namespace Authentication.Api.Services
{
    using Authentication.Infrastructure.Persistence;
    using DataContext;
    using Microsoft.AspNetCore.Identity;
    using Authentication.Domain.Entities;

    /// <summary>
    /// Hosted service that seeds authentication data on application startup.
    /// </summary>
    public class AuthenticationSeedHostedService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly bool _isTest;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticationSeedHostedService"/> class.
        /// </summary>
        /// <param name="serviceProvider">The service provider.</param>
        /// <param name="configuration">The application configuration.</param>
        public AuthenticationSeedHostedService(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _isTest = bool.Parse(configuration["IsTest"] ?? "false");
        }

        /// <inheritdoc />
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            if (_isTest)
                return;

            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ContextDB>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserBO>>();

            await AuthenticationSeed.SeedAsync(context, passwordHasher);
        }

        /// <inheritdoc />
        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
