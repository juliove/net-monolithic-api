namespace Authentication.Api.Controllers
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for handling users in the mobile system.
    /// </summary>
    [Route("api/app-users", Name = "UserApp")]
    [Authorize]
    [ApiController]
    public class UserAppController : Controller
    {
        #region Attributes

        private readonly IUserAppService _userAppService;
        //private readonly IEmailService emailService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAppController"/> class.
        /// </summary>
        public UserAppController(IUserAppService userAppService)
        {
            //this._accountService = _accountService;
            _userAppService = userAppService;
            //this.emailService = emailService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// Get User information.
        /// </summary>
        /// <remarks>Retrieves a mobile user by its Id.</remarks>
        /// <param name="Id">The User Id.</param>
        /// <returns>User model if found.</returns>
        /// <response code="200">User found.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">User not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var user = await _userAppService.Get(Id);
            if (user is not null)
                return Ok(user);
            return NotFound();
        }

        /// <summary>
        /// Get mobile users (paginated).
        /// </summary>
        /// <remarks>Retrieves a paginated list of mobile users with optional filters.</remarks>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">Search filter.</param>
        /// <param name="personId">Person Id filter.</param>
        /// <param name="companyId">Company Id filter.</param>
        /// <returns>List of mobile users.</returns>
        /// <response code="200">Returns list of mobile users.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet(Name = "get-mobile-users")]
        public async Task<IActionResult> Get([FromQuery] int pageSize = 10, [FromQuery] int pageIndex = 0, [FromQuery] string filter = "", [FromQuery] string personId = "", [FromQuery] string companyId = "")
        {
            IEnumerable<UserAppModel> dataUser = await _userAppService.GetAllPaginated(pageSize, pageIndex, filter, personId, companyId);
            return Ok(new
            {
                mobileUsers = dataUser,
                @params = new { pageSize, pageIndex },
                total = await _userAppService.GetTotalCount()
            });
        }

        /// <summary>
        /// Create mobile user.
        /// </summary>
        /// <remarks>Creates a new mobile user.</remarks>
        /// <param name="userModel">The user model.</param>
        /// <returns>Created user.</returns>
        /// <response code="201">User created.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost(Name = "create-mobile-user")]
        public async Task<IActionResult> Post([FromBody] UserAppModel userModel)
        {
            userModel = await _userAppService.Insert(userModel);
            if (!userModel.Id.Equals(Guid.Empty))
                return Created(string.Empty, userModel);
            ModelState.AddModelError("error", "User could not be created.");
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Update mobile user.
        /// </summary>
        /// <remarks>Updates an existing mobile user.</remarks>
        /// <param name="userModel">User model.</param>
        /// <returns>Updated user.</returns>
        /// <response code="200">User updated.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">User not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut(Name = "update-mobile-user")]
        public async Task<IActionResult> Put([FromBody] UserAppModel userModel)
        {
            await _userAppService.Update(userModel);
            return Ok(userModel);
        }

        /// <summary>
        /// Delete mobile user.
        /// </summary>
        /// <remarks>Deletes a mobile user by its Id.</remarks>
        /// <param name="Id">The User Id.</param>
        /// <returns>No content if deleted.</returns>
        /// <response code="204">User deleted.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">User not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _userAppService.Delete(Id);
            if (result)
                return NoContent();
            return NotFound();
        }

        #endregion
    }
}
