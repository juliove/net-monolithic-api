namespace Authentication.Api.Controllers
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Application.Service;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for handling rule-actions in the system.
    /// </summary>
    [Route("api/rule-actions")]
    [Authorize]
    [ApiController]
    public class RuleActionController : Controller
    {
        #region Attributes

        private readonly IRuleActionService _RuleActionService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleActionController"/> class.
        /// </summary>
        public RuleActionController(IRuleActionService RuleActionService)
        {
            _RuleActionService = RuleActionService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// Get RuleAction information.
        /// </summary>
        /// <remarks>Retrieves a rule-action by its Id.</remarks>
        /// <param name="Id">The RuleAction Id.</param>
        /// <returns>RuleAction model if found.</returns>
        /// <response code="200">RuleAction found.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">RuleAction not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var RuleAction = await _RuleActionService.Get(Id);
            if (RuleAction is not null)
                return Ok(RuleAction);
            return NotFound();
        }

        /// <summary>
        /// Get rule-actions (paginated).
        /// </summary>
        /// <remarks>Retrieves a paginated list of rule-actions with optional search.</remarks>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="q">Search text.</param>
        /// <returns>List of rule-actions.</returns>
        /// <response code="200">Returns list of rule-actions.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet(Name = "get-rule-actions")]
        public async Task<IActionResult> Get([FromQuery] int pageSize = 10,
                                             [FromQuery] int pageIndex = 0,
                                             [FromQuery] string q = "")
        {
            IEnumerable<RuleActionModel> dataRuleAction = await _RuleActionService.GetPaginated(pageSize, pageIndex, q);
            return Ok(new
            {
                RuleActions = dataRuleAction,
                @params = new { pageSize, pageIndex, q },
                total = await _RuleActionService.GetTotalCount()
            });
        }

        /// <summary>
        /// Create RuleAction.
        /// </summary>
        /// <remarks>Creates a new rule-action.</remarks>
        /// <param name="RuleActionModel">The rule-action model.</param>
        /// <returns>Created rule-action.</returns>
        /// <response code="201">RuleAction created.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost(Name = "create-rule-action")]
        public async Task<IActionResult> Post([FromBody] RuleActionModel RuleActionModel)
        {
            RuleActionModel = await _RuleActionService.Insert(RuleActionModel);
            if (!RuleActionModel.Id.Equals(Guid.Empty))
                return Created(string.Empty, RuleActionModel);
            ModelState.AddModelError("error", "RuleAction could not be created.");
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Update RuleAction.
        /// </summary>
        /// <remarks>Updates an existing rule-action.</remarks>
        /// <param name="RuleActionModel">RuleAction model.</param>
        /// <returns>Updated rule-action.</returns>
        /// <response code="200">RuleAction updated.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">RuleAction not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut(Name = "update-rule-action")]
        public async Task<IActionResult> Put([FromBody] RuleActionModel RuleActionModel)
        {
            await _RuleActionService.Update(RuleActionModel);
            return Ok(RuleActionModel);
        }

        /// <summary>
        /// Delete RuleAction.
        /// </summary>
        /// <remarks>Deletes a rule-action by its Id.</remarks>
        /// <param name="Id">The RuleAction Id.</param>
        /// <returns>No content if deleted.</returns>
        /// <response code="204">RuleAction deleted.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">RuleAction not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _RuleActionService.Delete(Id);
            if (result)
                return NoContent();
            return NotFound();
        }

        #endregion
    }
}
