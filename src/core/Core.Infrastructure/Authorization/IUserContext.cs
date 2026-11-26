
namespace Core.Infrastructure.Authorization
{
    using System.Security.Claims;

    /// <summary>
    /// Provides scoped access to current user's identity and authorization information.
    /// </summary>
    public interface IUserContext
    {
        /// <summary>
        /// Gets the unique identifier of the current user.
        /// </summary>
        Guid UserId { get; }

        /// <summary>
        /// Gets the type of the current user (e.g., "BO" for Back Office, "APP" for Mobile App).
        /// </summary>
        string UserType { get; }

        /// <summary>
        /// Indicates whether the current user is a Back Office user.
        /// </summary>
        bool IsBackOfficeUser { get; }

        /// <summary>
        /// Indicates whether the current user is a Mobile App user.
        /// </summary>
        bool IsAppUser { get; }

        /// <summary>
        /// Gets a list of permissions granted to the current user (primarily for Back Office users).
        /// Each permission string is typically in the format "module.action" (e.g., "appointments.create").
        /// </summary>
        IReadOnlyList<string> Permissions { get; }

        /// <summary>
        /// Checks if the current user has a specific permission.
        /// </summary>
        /// <param name="permission">The permission string to check.</param>
        /// <returns>True if the user has the permission, otherwise false.</returns>
        bool HasPermission(string permission);
    }
}
