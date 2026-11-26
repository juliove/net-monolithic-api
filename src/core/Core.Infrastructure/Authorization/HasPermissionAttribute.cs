
namespace Core.Infrastructure.Authorization
{
    using Microsoft.AspNetCore.Authorization;

    /// <summary>
    /// Specifies that access to a controller or action method is restricted to users
    /// who possess a specific permission claim.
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
            {
                throw new ArgumentException("Permission cannot be null or whitespace.", nameof(permission));
            }
            // The policy name is the permission itself, which the PermissionPolicyProvider will handle.
            Policy = permission;
        }
    }
}
