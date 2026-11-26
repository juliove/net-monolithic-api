namespace Core.Infrastructure.Authorization.Attributes;

using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Attribute for Shared endpoints (BackOffice with Perm OR AppUser Owner).
/// Policy: "HYBRID_{permission}_{routeParam}"
/// </summary>
public class AuthorizeResourceAttribute : AuthorizeAttribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthorizeResourceAttribute"/> class.
    /// </summary>
    /// <param name="permission">Permission required for BackOffice users.</param>
    /// <param name="resourceIdRouteParameter">Route parameter name for resource ID (default: "Id").</param>
    public AuthorizeResourceAttribute(string permission, string resourceIdRouteParameter = "Id")
    {
        if (string.IsNullOrWhiteSpace(permission))
            throw new ArgumentException("Permission cannot be null or whitespace.", nameof(permission));

        Policy = $"HYBRID_{permission}_{resourceIdRouteParameter}";
    }
}