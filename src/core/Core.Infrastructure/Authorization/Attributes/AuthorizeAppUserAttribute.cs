namespace Core.Infrastructure.Authorization.Attributes;

using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Attribute for App User endpoints requiring resource ownership.
/// Policy: "APP_{routeParam}"
/// </summary>
public class AuthorizeAppUserAttribute : AuthorizeAttribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthorizeAppUserAttribute"/> class.
    /// </summary>
    /// <param name="resourceIdRouteParameter">Route parameter name containing the resource ID (default: "Id").</param>
    public AuthorizeAppUserAttribute(string resourceIdRouteParameter = "Id")
    {
        Policy = $"APP_{resourceIdRouteParameter}";
    }
}