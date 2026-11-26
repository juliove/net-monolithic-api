namespace Authentication.Api.Controllers
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// This api implements a typical workflow for setting.
    /// </summary>
    [Route("api/setting")]
    [Authorize]
    [ApiController]
    public class SettingController : ControllerBase
    {
        #region Attributes

        private readonly ISettingService _settingService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SettingController"/> class.
        /// </summary>
        public SettingController(ISettingService settingService)
        {
            _settingService = settingService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// Get settings.
        /// </summary>
        /// <remarks>Retrieves the current application settings.</remarks>
        /// <returns>Setting model if found.</returns>
        /// <response code="200">Setting found.</response>
        /// <response code="404">Setting not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet()]
        public async Task<IActionResult> Get()
        {
            var Setting = await _settingService.Get();
            if (Setting is not null)
                return Ok(Setting);
            return NotFound();
        }

        /// <summary>
        /// Update setting.
        /// </summary>
        /// <remarks>Updates the application settings.</remarks>
        /// <param name="settingModel">Setting model.</param>
        /// <returns>Updated setting.</returns>
        /// <response code="200">Setting updated.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">Setting not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut(Name = "update-setting")]
        public async Task<IActionResult> Put([FromBody] SettingModel settingModel)
        {
            await _settingService.Update(settingModel);
            return Ok(settingModel);
        }

        #endregion
    }
}
