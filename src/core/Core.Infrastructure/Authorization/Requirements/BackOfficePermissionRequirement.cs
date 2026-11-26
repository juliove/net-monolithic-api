namespace Core.Infrastructure.Authorization.Requirements;

using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Requirement for Back Office users requiring a specific permission claim.
/// </summary>
public class BackOfficePermissionRequirement : IAuthorizationRequirement
{
    /// <summary>
    /// Gets the permission string required (e.g., "users.read", "appointments.create").
    /// </summary>
    public string Permission { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BackOfficePermissionRequirement"/> class.
    /// </summary>
    /// <param name="permission">The permission string (format: "module.action").</param>
    public BackOfficePermissionRequirement(string permission)
    {
        Permission = permission ?? throw new ArgumentNullException(nameof(permission));
    }
}