namespace Core.Infrastructure.Authorization.Extensions;

using Core.Infrastructure.Authorization.Handlers;
using Core.Infrastructure.Authorization.Policies;
using Core.Infrastructure.Authorization.Resolvers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Extension methods for registering Authorization infrastructure.
/// </summary>
public static class AuthorizationServiceCollectionExtensions
{
    /// <summary>
    /// Adds the complete Authorization Infrastructure (Handlers, Resolvers, Dynamic Policy Provider).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddKairosAuthorization(this IServiceCollection services)
    {
        // Handlers
        services.AddScoped<IAuthorizationHandler, BackOfficePermissionHandler>();
        services.AddScoped<IAuthorizationHandler, AppUserResourceOwnerHandler>();
        services.AddScoped<IAuthorizationHandler, HybridResourceAccessHandler>();

        // Resolvers
        services.AddScoped<IResourceOwnerResolver, UserAppOwnerResolver>();
        // Add other resolvers here as needed:
        // services.AddScoped<IResourceOwnerResolver, AppointmentOwnerResolver>();

        // Dynamic Policy Provider (Enables "BO_*", "APP_*", "HYBRID_*" policies)
        services.AddSingleton<IAuthorizationPolicyProvider, DynamicAuthorizationPolicyProvider>();

        return services;
    }
}