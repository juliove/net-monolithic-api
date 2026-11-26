namespace Core.Infrastructure.Authorization.Requirements;

using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Requirement for shared endpoints allowing either:
/// 1. BackOffice user with specific permission.
/// 2. AppUser owning the resource.
/// </summary>
public class HybridResourceAccessRequirement : IAuthorizationRequirement
{
    /// <summary>
    /// Gets the permission required for BackOffice users.
    /// </summary>
    public string Permission { get; }

    /// <summary>
    /// Gets the route parameter name containing the resource ID.
    /// </summary>
    public string ResourceIdRouteParameter { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="HybridResourceAccessRequirement"/> class.
    /// </summary>
    /// <param name="permission">Permission required for BackOffice users.</param>
    /// <param name="resourceIdRouteParameter">Route parameter name for resource ID (default: "Id").</param>
    public HybridResourceAccessRequirement(string permission, string resourceIdRouteParameter = "Id")
    {
        Permission = permission ?? throw new ArgumentNullException(nameof(permission));
        ResourceIdRouteParameter = resourceIdRouteParameter ?? "Id";
    }
}