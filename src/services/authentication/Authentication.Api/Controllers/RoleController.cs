namespace Authentication.Api.Controllers
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for handling roles in the system.
    /// </summary>
    [Route("api/roles")]
    [Authorize]
    [ApiController]
    public class RoleController : ControllerBase
    {
        #region Attributes

        private readonly IRoleService _roleService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleController"/> class.
        /// </summary>
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// Get Role information.
        /// </summary>
        /// <remarks>Retrieves a role by its Id.</remarks>
        /// <param name="Id">The Role Id.</param>
        /// <returns>Role model if found.</returns>
        /// <response code="200">Role found.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">Role not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var role = await _roleService.Get(Id);
            if (role is not null)
                return Ok(role);
            return NotFound();
        }

        /// <summary>
        /// Get roles (paginated).
        /// </summary>
        /// <remarks>Retrieves a paginated list of roles with optional filters.</remarks>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="q">Search text.</param>
        /// <param name="isActive">Filter by active status.</param>
        /// <returns>List of roles.</returns>
        /// <response code="200">Returns list of roles.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet(Name = "get-roles")]
        public async Task<IActionResult> Get([FromQuery] int pageSize = 10,
                                             [FromQuery] int pageIndex = 0,
                                             [FromQuery] string q = "", [FromQuery] bool? isActive = null)
        {
            IEnumerable<RoleModel> dataRole = await _roleService.GetPaginated(pageSize, pageIndex, q, isActive);
            return Ok(new
            {
                roles = dataRole,
                @params = new { pageSize, pageIndex, q },
                total = await _roleService.GetTotalCount()
            });
        }

        /// <summary>
        /// Create Role.
        /// </summary>
        /// <remarks>Creates a new role.</remarks>
        /// <param name="roleModel">The role model.</param>
        /// <returns>Created role.</returns>
        /// <response code="201">Role created.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost(Name = "create-role")]
        public async Task<IActionResult> Post([FromBody] RoleModel roleModel)
        {
            roleModel = await _roleService.Insert(roleModel);
            if (!roleModel.Id.Equals(Guid.Empty))
                return Created(string.Empty, roleModel);
            ModelState.AddModelError("error", "Role could not be created.");
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Update role.
        /// </summary>
        /// <remarks>Updates an existing role.</remarks>
        /// <param name="roleModel">Role model.</param>
        /// <returns>Updated role.</returns>
        /// <response code="200">Role updated.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">Role not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut(Name = "update-role")]
        public async Task<IActionResult> Put([FromBody] RoleModel roleModel)
        {
            await _roleService.Update(roleModel);
            return Ok(roleModel);
        }

        /// <summary>
        /// Delete Role.
        /// </summary>
        /// <remarks>Logically deletes a role by its Id.</remarks>
        /// <param name="Id">Role Id.</param>
        /// <returns>NoContent if deleted.</returns>
        /// <response code="204">Role deleted.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="404">Role not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _roleService.Delete(Id);
            if (result)
                return NoContent();
            return NotFound();
        }

        #endregion
    }
}
