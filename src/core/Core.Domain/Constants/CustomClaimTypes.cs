
namespace Core.Domain.Constants
{
    /// <summary>
    /// Defines custom claim types used in the application.
    /// </summary>
    public static class CustomClaimTypes
    {
        /// <summary>
        /// Represents the type of user (e.g., "BO" for Back Office, "APP" for Mobile App).
        /// </summary>
        public const string UserType = "user_type";

        /// <summary>
        /// Represents a specific permission granted to a user.
        /// Permissions are typically in the format "module.action" (e.g., "appointments.create").
        /// </summary>
        public const string Permission = "perm";
    }
}
