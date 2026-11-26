namespace Core.Infrastructure.Authorization.Attributes;

using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Attribute for Back Office endpoints requiring a specific permission.
/// Policy: "BO_{permission}"
/// </summary>
public class HasPermissionAttribute : AuthorizeAttribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HasPermissionAttribute"/> class
    /// with the specified permission.
    /// </summary>
    /// <param name="permission">The permission string required (e.g., "module.action").</param>
    public HasPermissionAttribute(string permission)
    {
        if (string.IsNullOrWhiteSpace(permission))
            throw new ArgumentException("Permission cannot be null or whitespace.", nameof(permission));
        
        Policy = $"BO_{permission}";
    }
}