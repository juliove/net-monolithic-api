
namespace Core.Infrastructure.Authorization
{
    using Microsoft.AspNetCore.Authorization;

    /// <summary>
    /// Represents an authorization requirement for a specific permission.
    /// </summary>
    public class PermissionRequirement : IAuthorizationRequirement
    {
        /// <summary>
        /// Gets the required permission string.
        /// </summary>
        public string Permission { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionRequirement"/> class.
        /// </summary>
        /// <param name="permission">The permission string (e.g., "module.action").</param>
        public PermissionRequirement(string permission)
        {
            Permission = permission ?? throw new ArgumentNullException(nameof(permission));
        }
    }
}
