namespace Authentication.Application.IServices
{
    /// <summary>
    /// Service interface to Email.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        ///  Send Email to reset password to users of Back office.
        /// </summary>
        /// <param name="isNewPassword">Password initial or reseated.</param>
        /// <param name="name">User name.</param>
        /// <param name="email">User email.</param>
        /// <param name="newPassword">New Password.</param>
        /// <returns>True if email was send. False in case of exception</returns>
        Task<bool> EmailUserBOResetPassword(bool isNewPassword, string name, string email, string newPassword);

        /// <summary>
        /// Forgot password.
        /// </summary>
        /// <param name="email">User email</param>
        /// <param name="url">Route to open screen to password changed</param>
        /// <returns>True if the subject is successful and false if an error occurred</returns>
        Task<bool> ForgotPassword(string email, string url);
    }
}
