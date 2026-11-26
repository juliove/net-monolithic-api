namespace Authentication.Api.Controllers
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for handling sessions in the mobile system.
    /// </summary>
    [Route("api/sessions-app")]
    [AllowAnonymous]
    [ApiController]
    public class SessionAppController : ControllerBase
    {
        #region Attributes

        private readonly IAccountAppService _accountAppService;
        private readonly IUserAppService _userAppService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionController"/> class.
        /// </summary>
        public SessionAppController(IAccountAppService accountAppService,
                                    IUserAppService userAppService)
        {
            _accountAppService = accountAppService;
            _userAppService = userAppService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// User Login (mobile).
        /// </summary>
        /// <remarks>Authenticates a mobile user with email and password.</remarks>
        /// <param name="model">Session model.</param>
        /// <returns>Account model if successful.</returns>
        /// <response code="200">Successful login.</response>
        /// <response code="400">Bad request. Invalid credentials.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost("login-app", Name = "login-app")]
        public async Task<IActionResult> Post([FromBody] SessionModel model)
        {
            var accountAppModel = await _accountAppService.PasswordSignInAsync(model);
            if (accountAppModel.User is not null)
                return Ok(accountAppModel);
            ModelState.AddModelError(string.Empty, "Invalid credentials");
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Register mobile user.
        /// </summary>
        /// <remarks>Registers a new user from the mobile app.</remarks>
        /// <param name="userModel">User model.</param>
        /// <returns>Created user.</returns>
        /// <response code="200">User created.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost("register-user-app", Name = "register-user-app")]
        public async Task<IActionResult> Post([FromBody] UserAppModel userModel)
        {
            var userApp = await _userAppService.Insert(userModel);
            return Ok(userApp);
        }

        /// <summary>
        /// Confirm email (mobile).
        /// </summary>
        /// <remarks>Confirms a user email using a token.</remarks>
        /// <param name="UserConfirmModel">Confirm model.</param>
        /// <returns>Ok if confirmed.</returns>
        /// <response code="200">Email confirmed.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost("confirm-email-app", Name = "confirm-email-app")]
        public async Task<IActionResult> Post(UserConfirmModel UserConfirmModel)
        {
            var userExist = await _accountAppService.ConfirmEmail(UserConfirmModel);
            return Ok(userExist);
        }

        /// <summary>
        /// Forgot password (mobile).
        /// </summary>
        /// <remarks>Sends a password reset link to the user email.</remarks>
        /// <param name="forgotPasswordModel">Forgot password model.</param>
        /// <returns>Ok if email sent.</returns>
        /// <response code="200">Email sent.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost("forgot-password-app", Name = "forgot-password-app")]
        public async Task<IActionResult> Post(ForgotPasswordModel forgotPasswordModel)
        {
            var callbackurl = await _accountAppService.GeneratePasswordResetToken(forgotPasswordModel.Email);
            return Ok(true);
        }

        /// <summary>
        /// Reset password (mobile).
        /// </summary>
        /// <remarks>Resets the user password using a token.</remarks>
        /// <param name="model">Reset password model.</param>
        /// <returns>Ok if reset.</returns>
        /// <response code="200">Password reset.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost("reset-password-app", Name = "reset-password-app")]
        public async Task<IActionResult> Post(ResetPasswordModel model)
        {
            var passwordIsReset = await this._accountAppService.ResetPassword(model);
            return Ok(passwordIsReset);
        }

        /// <summary>
        /// Logout (mobile).
        /// </summary>
        /// <remarks>Logs out a mobile user session.</remarks>
        /// <param name="logout">Logout model.</param>
        /// <returns>Ok if logged out.</returns>
        /// <response code="200">User logged out.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost("logout-app", Name = "logout-app")]
        public async Task<IActionResult> Post(LogoutModel logout)
        {
            var userIsLogout = await this._accountAppService.Logout(logout.UserId);
            return Ok(userIsLogout);
        }

        #endregion
    }
}
