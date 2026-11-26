namespace Authentication.Api.Controllers
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for handling users in the Back Office system.
    /// </summary>
    [Route("api/users")]
    [Authorize]
    [ApiController]
    public class UserController : Controller
    {
        #region Attributes

        private readonly IUserService _userService;
        private readonly IEmailService _emailService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="UserController"/> class.
        /// </summary>
        public UserController(IUserService userService, IEmailService emailService)
        {
            _userService = userService;
            _emailService = emailService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// Get User information.
        /// </summary>
        /// <remarks>
        /// Retrieves a Back Office user by its Id.
        /// </remarks>
        /// <param name="Id">The User Id.</param>
        /// <returns>User model if found.</returns>
        /// <response code="200">User found.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">User not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var user = await _userService.Get(Id);
            if (user is not null)
                return Ok(user);
            return NotFound();
        }

        /// <summary>
        /// Get Back Office users (paginated).
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of Back Office users with optional filters.
        /// </remarks>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="q">Search text.</param>
        /// <param name="role">Filter by role.</param>
        /// <param name="status">Filter by status.</param>
        /// <param name="personId">Filter by person Id.</param>
        /// <returns>Paginated list of users.</returns>
        /// <response code="200">List of users (can be empty).</response>
        /// <response code="400">Invalid query parameters.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet(Name = "get-users")]
        public async Task<IActionResult> Get([FromQuery] int pageSize = 10,
                                             [FromQuery] int pageIndex = 0,
                                             [FromQuery] string q = "",
                                             [FromQuery] string role = "",
                                             [FromQuery] string status = "",
                                             [FromQuery] string personId = "")
        {
            IEnumerable<UserBOModel> dataUser = await _userService.GetAllPaginated(pageSize, pageIndex, q, role, status, personId);
            return Ok(new
            {
                users = dataUser,
                @params = new { pageSize, pageIndex, q, status },
                total = await _userService.GetTotalCount()
            });
        }

        /// <summary>
        /// Create User.
        /// </summary>
        /// <remarks>
        /// Creates a new Back Office user and sends a reset password email.
        /// Username and Email must be unique.
        /// </remarks>
        /// <param name="userModel">User model.</param>
        /// <returns>Created user model.</returns>
        /// <response code="201">User created.</response>
        /// <response code="400">Invalid input or duplicate username/email.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost(Name = "create-user")]
        public async Task<IActionResult> Post([FromBody] UserBOModel userModel)
        {
            userModel = await _userService.Insert(userModel);
            if (!userModel.Id.Equals(Guid.Empty))
            {
                var userBOModel = await _userService.Get(userModel.Id);
                var result = await _emailService.EmailUserBOResetPassword(false, userBOModel.PersonModel.Name + " " + userBOModel.PersonModel.LastName, userBOModel.Email, userModel.Password!);
                return Created(string.Empty, userModel);
            }
            ModelState.AddModelError("error", "User could not be created.");
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Update user.
        /// </summary>
        /// <remarks>
        /// Updates an existing Back Office user.
        /// </remarks>
        /// <param name="userModel">User model.</param>
        /// <returns>Updated user model.</returns>
        /// <response code="200">User updated.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">User not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut(Name = "update-user")]
        public async Task<IActionResult> Put([FromBody] UserBOModel userModel)
        {
            await _userService.Update(userModel);
            return Ok(userModel);
        }

        /// <summary>
        /// Delete User.
        /// </summary>
        /// <remarks>
        /// Logically deletes a Back Office user by its Id.
        /// </remarks>
        /// <param name="Id">User Id.</param>
        /// <returns>No content if deleted.</returns>
        /// <response code="204">User deleted.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">User not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _userService.Delete(Id);
            if (result)
                return NoContent();
            return NotFound();
        }

        #endregion
    }
}
