namespace Authentication.Api.Controllers
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Application.Service;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for handling actions by module in the system.
    /// </summary>
    [Route("api/actions")]
    [Authorize]
    [ApiController]
    public class ActionController : ControllerBase
    {
        #region Attributes

        private readonly IActionService _ActionService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionController"/> class.
        /// </summary>
        public ActionController(IActionService ActionService)
        {
            _ActionService = ActionService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// Get Action information.
        /// </summary>
        /// <remarks>Retrieves an action by its Id.</remarks>
        /// <param name="Id">The Action Id.</param>
        /// <returns>Action model if found.</returns>
        /// <response code="200">Action found.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">Action not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var Action = await _ActionService.Get(Id);
            if (Action is not null)
                return Ok(Action);
            return NotFound();
        }

        /// <summary>
        /// Get actions (paginated).
        /// </summary>
        /// <remarks>Retrieves a paginated list of actions.</remarks>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <returns>List of actions.</returns>
        /// <response code="200">Returns list of actions.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet(Name = "get-actions")]
        public async Task<IActionResult> Get([FromQuery] int pageSize = 10,
                                             [FromQuery] int pageIndex = 0)
        {
            IEnumerable<ActionModel> dataAction = await _ActionService.GetPaginated(pageSize, pageIndex);
            return Ok(new
            {
                Actions = dataAction,
                @params = new { pageSize, pageIndex },
                total = await _ActionService.GetTotalCount()
            });
        }

        /// <summary>
        /// Create Action.
        /// </summary>
        /// <remarks>Creates a new action.</remarks>
        /// <param name="ActionModel">The action model.</param>
        /// <returns>Created action.</returns>
        /// <response code="201">Action created.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost(Name = "create-action")]
        public async Task<IActionResult> Post([FromBody] ActionModel ActionModel)
        {
            ActionModel = await _ActionService.Insert(ActionModel);
            if (!ActionModel.Id.Equals(Guid.Empty))
                return Created(string.Empty, ActionModel);
            ModelState.AddModelError("error", "Action could not be created.");
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Update Action.
        /// </summary>
        /// <remarks>Updates an existing action.</remarks>
        /// <param name="ActionModel">Action model.</param>
        /// <returns>Updated action.</returns>
        /// <response code="200">Action updated.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">Action not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut(Name = "update-action")]
        public async Task<IActionResult> Put([FromBody] ActionModel ActionModel)
        {
            await _ActionService.Update(ActionModel);
            return Ok(ActionModel);
        }

        /// <summary>
        /// Delete Action.
        /// </summary>
        /// <remarks>Deletes an action by its Id.</remarks>
        /// <param name="Id">The Action Id.</param>
        /// <returns>No content if deleted.</returns>
        /// <response code="204">Action deleted.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">Action not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var ActionId = await _ActionService.Delete(Id);
            if (ActionId)
                return NoContent();
            return NotFound();
        }

        #endregion
    }
}
