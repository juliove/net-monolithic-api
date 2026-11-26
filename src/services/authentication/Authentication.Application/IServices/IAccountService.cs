namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;

    /// <summary>
    /// Service interface to Account BackOffice.
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// Build url endpoint.
        /// </summary>
        /// <param name="UserBOModel">User model</param>
        /// <param name="userName">User name</param>
        /// <returns>Url endpoint to confirm user from email</returns>
        string buildCallbackurl(UserBOModel UserBOModel, string userName);

        /// <summary>
        /// Confirm user email.
        /// </summary>
        /// <param name="UserConfirmModel">Model to confirm user</param>
        /// <returns>True if Success. False in case of exception</returns>
        Task<bool> ConfirmEmail(UserConfirmModel UserConfirmModel);

        /// <summary>
        /// Change user password.
        /// </summary>
        /// <param name="ChangePasswordModel"></param>
        /// <returns>True if password was changed. False in exception case</returns>
        Task<bool> ChangePassword(ChangePasswordModel ChangePasswordModel);

        /// <summary>
        /// Validate login credentials
        /// </summary>
        /// <param name="model"></param>
        /// <returns>if the user exist return true. If not exist return false</returns>
        Task<AccountModel> PasswordSignInAsync(SessionModel model);

        /// <summary>
        /// Build a url to recovery password.
        /// </summary>
        /// <param name="email">User email.</param>
        /// <returns>A url.</returns>
        Task<string> GeneratePasswordResetToken(string email);

        /// <summary>
        /// Reset Password.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>User if password is reset. Null else</returns>
        Task<UserBO?> ResetPassword(ResetPasswordModel model);

        /// <summary>
        /// Close a user session.
        /// </summary>
        /// <param name="id">User identifier</param>
        /// <returns>True isf session is closed</returns>
        Task<bool> Logout(Guid id);
    }
}
