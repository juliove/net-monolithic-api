namespace Core.Infrastructure.Authorization.Requirements;

using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Requirement for App Users requiring ownership of the requested resource.
/// </summary>
public class AppUserResourceOwnershipRequirement : IAuthorizationRequirement
{
    /// <summary>
    /// Gets the route parameter name containing the resource ID (e.g., "Id", "userId").
    /// </summary>
    public string ResourceIdRouteParameter { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AppUserResourceOwnershipRequirement"/> class.
    /// </summary>
    /// <param name="resourceIdRouteParameter">Route parameter name containing the resource ID (default: "Id").</param>
    public AppUserResourceOwnershipRequirement(string resourceIdRouteParameter = "Id")
    {
        ResourceIdRouteParameter = resourceIdRouteParameter ?? "Id";
    }
}