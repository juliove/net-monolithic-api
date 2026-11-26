namespace Authentication.Api.Controllers
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Application.Service;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for handling rules in the system.
    /// </summary>
    [Route("api/rules")]
    [Authorize]
    [ApiController]
    public class RuleController : Controller
    {
        #region Attributes

        private readonly IRuleService _RuleService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleController"/> class.
        /// </summary>
        public RuleController(IRuleService RuleService)
        {
            _RuleService = RuleService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// Get Rule information.
        /// </summary>
        /// <remarks>Retrieves a rule by its Id.</remarks>
        /// <param name="Id">The Rule Id.</param>
        /// <returns>Rule model if found.</returns>
        /// <response code="200">Rule found.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">Rule not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var Rule = await _RuleService.Get(Id);
            if (Rule is not null)
                return Ok(Rule);
            return NotFound();
        }

        /// <summary>
        /// Get rules (paginated).
        /// </summary>
        /// <remarks>Retrieves a paginated list of rules.</remarks>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <returns>List of rules.</returns>
        /// <response code="200">Returns list of rules.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet(Name = "get-rules")]
        public async Task<IActionResult> Get([FromQuery] int pageSize = 10,
                                             [FromQuery] int pageIndex = 0)
        {
            IEnumerable<RuleModel> dataRule = await _RuleService.GetPaginated(pageSize, pageIndex);
            return Ok(new
            {
                Rules = dataRule,
                @params = new { pageSize, pageIndex },
                total = await _RuleService.GetTotalCount()
            });
        }

        /// <summary>
        /// Create Rule.
        /// </summary>
        /// <remarks>Creates a new rule.</remarks>
        /// <param name="RuleModel">The rule model.</param>
        /// <returns>Created rule.</returns>
        /// <response code="201">Rule created.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost(Name = "create-rule")]
        public async Task<IActionResult> Post([FromBody] RuleModel RuleModel)
        {
            RuleModel = await _RuleService.Insert(RuleModel);
            if (!RuleModel.Id.Equals(Guid.Empty))
                return Created(string.Empty, RuleModel);
            ModelState.AddModelError("error", "Rule could not be created.");
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Update Rule.
        /// </summary>
        /// <remarks>Updates an existing rule.</remarks>
        /// <param name="RuleModel">Rule model.</param>
        /// <returns>Updated rule.</returns>
        /// <response code="200">Rule updated.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">Rule not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut(Name = "update-rule")]
        public async Task<IActionResult> Put([FromBody] RuleModel RuleModel)
        {
            await _RuleService.Update(RuleModel);
            return Ok(RuleModel);
        }

        /// <summary>
        /// Delete Rule.
        /// </summary>
        /// <remarks>Deletes a rule by its Id.</remarks>
        /// <param name="Id">The Rule Id.</param>
        /// <returns>No content if deleted.</returns>
        /// <response code="204">Rule deleted.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">Rule not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _RuleService.Delete(Id);
            if (result)
                return NoContent();
            return NotFound();
        }

        #endregion
    }
}
