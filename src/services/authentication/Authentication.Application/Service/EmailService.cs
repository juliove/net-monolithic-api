namespace Authentication.Application.Service
{
    using System.Net.Mail;
    using System.Net;
    using Authentication.Application.IServices;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Service to send Email.
    /// </summary>
    public class EmailService : IEmailService
    {
        #region Attributes

        private string _host;
        private int _port;
        private bool _enableSsl;
        private string _address;
        private NetworkCredential _credentials;
        private readonly ISettingService _settingService;
        private SmtpClient _smtpClient;
        private readonly IUserService _userService;
        private readonly IConfiguration _config;

        #endregion

        #region Constructor

        public EmailService(IUserService userService, ISettingService settingService, IConfiguration config)
        {
            _settingService = settingService;
            _userService = userService;
            var settingModel = Task.Run(async () => await _settingService.Get()).GetAwaiter().GetResult();

            _host = settingModel.HostEmailServer;
            _port = settingModel.PortEmailServer;
            _enableSsl = true;
            _address = settingModel.AddressEmailServer;
            _credentials = new NetworkCredential(settingModel.AddressEmailServer, settingModel.PasswordEmailServer);

            _smtpClient = new SmtpClient
            {
                Host = _host,
                Port = _port,
                EnableSsl = _enableSsl,
                UseDefaultCredentials = false,
                Credentials = _credentials,
                DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network,
            };
            _settingService = settingService;
            _config = config;
        }

        #endregion

        /// <summary>
        ///  Send Email to reset password to users of Back office.
        /// </summary>
        /// <param name="isNewPassword">Password initial or reseated.</param>
        /// <param name="name">User name.</param>
        /// <param name="email">User email.</param>
        /// <param name="password">New Password.</param>
        /// <returns>True if email was send. False in case of exception</returns>
        public async Task<bool> EmailUserBOResetPassword(bool isNewPassword, string name, string email, string password)
        {
            try
            {
                string EmailBody = string.Empty;
                string wordNew = isNewPassword ? "new" : "";

                EmailBody = "<div dir=\"ltr\">" +
                     "<b>Dear " + name + ",</b>" +
                     "<div>Welcome to the back office of myapinet.</div>" +
                      "<br>" +
                      "<div>Your " + wordNew + " password has been successfully reset.</div>" +
                      "<div>If you did not request this change, please contact support immediately.</div>" +
                         "<br>" +
                         "<div>Best regards,</div>" +
                         "<div>The myapinet Team</div>" +
                            "<div><i>Please do not reply to this email, as it is automatically generated.</i>" + "</div>" +
                      "</div>";


                using (var message = new MailMessage(_address, email)
                {
                    Subject = "QUOCA Support Team - User Back Office",
                    IsBodyHtml = true,
                    Body = EmailBody
                })
                {
                    await _smtpClient.SendMailAsync(message);
                }

                return true;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Forgot password.
        /// </summary>
        /// <param name="email">User email</param>
        /// <param name="url">Route to open screen to password changed</param>
        /// <param name="IsBackOffice">True if the user is from Back office</param>
        /// <returns>True if the subject is successful and false if an error occurred</returns>
        public async Task<bool> ForgotPassword(string email, string url)
        {

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(url))
            {
                throw new Exception("Not registered email");
            }

            var userModel = await _userService.GetByEmail(email);
            if (userModel == null)
                return false;
            try
            {
                string EmailBody = string.Empty;

                EmailBody = "<div dir=\"ltr\">" +
                "<b>Dear " + userModel.Email + ",</b>" +
                "<br><br>" +
                "<div>We received a request to reset your password. You can set a new password by clicking the link below:</div>" +
                "<br>" +
                "<div><a href=\"" + url + "\">Reset Password </a></div>" +
                "<br><br>" +
                "<div>This link will expire in " + Convert.ToInt16(_config["Token_Expiration_Email"] ?? "5") + " minutes</div>" +
                "<br>" +
                "<div>If you did not request this change, please ignore this email or contact support if you have concerns.</div>" +
                "<br>" +
                "<div>Best regards,</div>" +
                "<div>The myapinet Team</div>" +
                "<div><i>Please do not reply to this email, as it is automatically generated.</i></div>" +
            "</div>";

                using (var message = new MailMessage(_address, email)
                {
                    Subject = "QUOCA Support Team - User Back Office",
                    IsBodyHtml = true,
                    Body = EmailBody
                })
                {
                    await _smtpClient.SendMailAsync(message);
                }

                return true;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return false;
            }
        }

    }
}


