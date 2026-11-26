namespace Authentication.Api.Controllers
{
    using System.ComponentModel.DataAnnotations;
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Application.Service;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for handling sessions in the Back Office system.
    /// </summary>
    [Route("api/sessions")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        #region Attributes

        private readonly IAccountService _accountService;
        private readonly IEmailService _emailService;
        private readonly IUserService _userService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionController"/> class.
        /// </summary>
        public SessionController(IAccountService accountsService,
                                 IUserService userService,
                                 IEmailService emailService)
        {
            _accountService = accountsService;
            _userService = userService;
            _emailService = emailService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// User Login.
        /// </summary>
        /// <remarks>Authenticates a Back Office user with email and password.</remarks>
        /// <param name="model">The session model.</param>
        /// <returns>Account model if successful.</returns>
        /// <response code="200">Successful login.</response>
        /// <response code="400">Invalid credentials.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost("login", Name = "login")]
        [AllowAnonymous]
        public async Task<IActionResult> Post([FromBody] SessionModel model)
        {
            var accountModel = await _accountService.PasswordSignInAsync(model);

            if (accountModel.User is not null)
                return Ok(accountModel);

            ModelState.AddModelError(string.Empty, "Invalid credentials");
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Send message to email address to confirm user.
        /// </summary>
        /// <remarks>
        /// This method will require the token and will decode it to ensure it is valid. When the token has been successfully validated, 
        /// the Login form will be displayed allowing the user can login. 
        /// </remarks>
        /// <param name="UserConfirmModel">Model to confirm user</param>
        /// <returns>Ok if successful</returns>
        /// <response code="200">Successful modify</response>
        /// <response code="400">Bad Request. Incorrect parameters(input data). Connection error and other exceptions types</response>
        /// <response code="500">Internal Server Error. Exception that does not allow linking to the service</response>
        [HttpPost("confirm-email", Name = "confirm-email")]
        [AllowAnonymous]
        public async Task<IActionResult> Post(UserConfirmModel UserConfirmModel)
        {
            if (UserConfirmModel.IsUserBO)
            {
                var userExist = await this._accountService.ConfirmEmail(UserConfirmModel);
                return Ok(userExist);
            }
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Get URL email validation to Forgot Password process. 
        /// </summary>
        /// <remarks>
        /// This method returns an URL that contains a one-time link to get used on user email validation.
        /// </remarks>
        /// <param name="forgotPasswordModel">Forgot Password model.</param>
        /// <returns>Ok if successful.</returns>
        /// <response code="200">Successful modify.</response>
        /// <response code="400">Bad Request. Incorrect parameters(input data). Connection error and other exceptions types.</response>
        /// <response code="500">Internal Server Error. Exception that does not allow linking to the service.</response>
        [HttpPost("forgot-password", Name = "forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> Post(ForgotPasswordModel forgotPasswordModel)
        {
            var callBackUrl = await this._accountService.GeneratePasswordResetToken(forgotPasswordModel.Email);
            bool response = await _emailService.ForgotPassword(forgotPasswordModel.Email, callBackUrl);
            return Ok(true);
        }

        /// <summary>
        /// Set New user password from Forgot Password process.
        /// </summary>
        /// <remarks>
        /// This method will require the token and will decode it to ensure it is valid. When the token has been successfully validated, 
        /// a form will be displayed allowing the user to reset their password. 
        /// </remarks>
        /// <param name="model">the ResetPasswordModel</param>
        /// <returns>Ok if successful</returns>
        /// <response code="200">Successful modify</response>
        /// <response code="400">Bad Request. Incorrect parameters(input data). Connection error and other exceptions types</response>
        /// <response code="500">Internal Server Error. Exception that does not allow linking to the service</response>
        [HttpPost("reset-password", Name = "reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordModel model)
        {
            if (model.IsUserBO)
            {
                var user = await _accountService.ResetPassword(model);
                if (user is not null)
                {
                    var userBOModel = await _userService.Get(user.Id);
                    var result = await _emailService.EmailUserBOResetPassword(
                        true,
                        userBOModel.PersonModel.Name + " " + userBOModel.PersonModel.LastName,
                        userBOModel.Email,
                        user.PasswordHash!);
                    return Ok();
                }
            }
            return BadRequest(ModelState);
        }

        /// <summary>
        /// logOut.
        /// </summary>
        /// <remarks>
        /// This method close current user logged session.
        /// Once logged out, you need login in your application again.
        /// </remarks>
        /// <returns>Ok if successful.</returns>
        /// <response code="200">Successful modify.</response>
        /// <response code="400">Bad Request. Incorrect parameters(input data). Connection error and other exceptions types.</response>
        /// <response code="500">Internal Server Error. Exception that does not allow linking to the service.</response>
        [HttpPost("logout", Name = "logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Post(LogoutModel logout)
        {
            var userIsLogout = await this._accountService.Logout(logout.UserId);
            return Ok(userIsLogout);
        }

        /// <summary>
        /// Change Password.
        /// </summary>
        /// <remarks>
        /// This method changes user password.
        /// </remarks>
        /// <returns>Ok if successful.</returns>
        /// <response code="200">Successful modify.</response>
        /// <response code="400">Bad Request. Incorrect parameters(input data). Connection error and other exceptions types.</response>
        /// <response code="500">Internal Server Error. Exception that does not allow linking to the service.</response>
        [Authorize]
        [HttpPost("change-password", Name = "change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
        {
            var changed = await _accountService.ChangePassword(model);
            return Ok(changed);
        }

        #endregion
    }
}
