namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;

    /// <summary>
    /// Service interface to Account mobile.
    /// </summary>
    public interface IAccountAppService
    {
        /// <summary>
        /// Build url endpoint.
        /// </summary>
        /// <param name="UserAppModel">User model</param>
        /// <param name="userName">User name</param>
        /// <returns>Url endpoint to confirm user from email</returns>
        string buildCallbackurl(UserAppModel UserAppModel, string userName);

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
        /// <returns>True if password was chaged. False in exception case</returns>
        Task<bool> ChangePassword(ChangePasswordModel ChangePasswordModel);

        /// <summary>
        /// Validate login credencials
        /// </summary>
        /// <param name="model"></param>
        /// <returns>if the user exist return true. If not exist return false</returns>
        Task<AccountAppModel> PasswordSignInAsync(SessionModel model);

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
        /// <returns>True if password is reseted. False if user is null</returns>
        Task<bool> ResetPassword(ResetPasswordModel model);

        /// <summary>
        /// Close a user session.
        /// </summary>
        /// <param name="id">User identifier</param>
        /// <returns>True isf session is closed</returns>
        Task<bool> Logout(Guid id);
    }
}
