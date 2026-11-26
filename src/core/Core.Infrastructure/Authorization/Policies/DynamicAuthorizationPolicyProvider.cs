namespace Core.Infrastructure.Authorization.Policies;

using Core.Infrastructure.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

/// <summary>
/// Dynamic Policy Provider.
/// Parses policy names like: "BO_Permission:users.read" | "APP_Owner:Id" | "HYBRID:userapp.read:Id"
/// </summary>
public class DynamicAuthorizationPolicyProvider : DefaultAuthorizationPolicyProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DynamicAuthorizationPolicyProvider"/> class.
    /// </summary>
    /// <param name="options">Authorization options.</param>
    public DynamicAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options) : base(options) { }

    /// <inheritdoc />
    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith("BO_", StringComparison.OrdinalIgnoreCase))
        {
            var permission = policyName.Substring(3); // "BO_users.read" -> "users.read"
            var policy = new AuthorizationPolicyBuilder()
                .AddRequirements(new BackOfficePermissionRequirement(permission))
                .Build();
            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        if (policyName.StartsWith("APP_", StringComparison.OrdinalIgnoreCase))
        {
            var param = policyName.Substring(4); // "APP_Id" -> "Id"
            var paramName = string.IsNullOrEmpty(param) ? "Id" : param;
            var policy = new AuthorizationPolicyBuilder()
                .AddRequirements(new AppUserResourceOwnershipRequirement(paramName))
                .Build();
            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        if (policyName.StartsWith("HYBRID_", StringComparison.OrdinalIgnoreCase))
        {
            // Format: "HYBRID_permission_param"
            var parts = policyName.Substring(7).Split('_', 2); // "HYBRID_userapp.read_Id"
            if (parts.Length == 2)
            {
                var permission = parts[0];
                var param = parts[1];
                var policy = new AuthorizationPolicyBuilder()
                    .AddRequirements(new HybridResourceAccessRequirement(permission, param))
                    .Build();
                return Task.FromResult<AuthorizationPolicy?>(policy);
            }
        }

        return base.GetPolicyAsync(policyName);
    }
}