namespace Authentication.Api.Controllers
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Application.Service;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for handling persons in the system.
    /// </summary>
    [Route("api/persons")]
    [Authorize]
    [ApiController]
    public class PersonController : Controller
    {
        #region Attributes

        private readonly IPersonService _personService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="PersonController"/> class.
        /// </summary>
        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }

        #endregion

        #region Request Methods

        /// <summary>
        /// Get Person information.
        /// </summary>
        /// <remarks>Retrieves a person by its Id.</remarks>
        /// <param name="Id">The Person Id.</param>
        /// <returns>Person model if found.</returns>
        /// <response code="200">Person found.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">Person not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var person = await _personService.Get(Id);
            if (person is not null)
                return Ok(person);
            return NotFound();
        }

        /// <summary>
        /// Get persons (paginated).
        /// </summary>
        /// <remarks>Retrieves a paginated list of persons with optional search.</remarks>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="q">Search text.</param>
        /// <returns>List of persons.</returns>
        /// <response code="200">Returns list of persons.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet(Name = "get-persons")]
        public async Task<IActionResult> Get([FromQuery] int pageSize = 10,
                                             [FromQuery] int pageIndex = 0,
                                             [FromQuery] string q = "")
        {
            IEnumerable<PersonModel> dataPerson = await _personService.GetPaginated(pageSize, pageIndex, q);
            return Ok(new
            {
                persons = dataPerson,
                @params = new { pageSize, pageIndex, q },
                total = await _personService.GetTotalCount()
            });
        }

        /// <summary>
        /// Create Person.
        /// </summary>
        /// <remarks>Creates a new person.</remarks>
        /// <param name="personModel">The person model.</param>
        /// <returns>Created person.</returns>
        /// <response code="201">Person created.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost(Name = "create-person")]
        public async Task<IActionResult> Post([FromBody] PersonModel personModel)
        {
            personModel = await _personService.Insert(personModel);
            if (!personModel.Id.Equals(Guid.Empty))
                return Created(string.Empty, personModel);
            ModelState.AddModelError("error", "Person could not be created.");
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Update person.
        /// </summary>
        /// <remarks>Updates an existing person.</remarks>
        /// <param name="personModel">Person model.</param>
        /// <returns>Updated person.</returns>
        /// <response code="200">Person updated.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">Person not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut(Name = "update-person")]
        public async Task<IActionResult> Put([FromBody] PersonModel personModel)
        {
            await _personService.Update(personModel);
            return Ok(personModel);
        }

        /// <summary>
        /// Delete Person.
        /// </summary>
        /// <remarks>Deletes a person by its Id.</remarks>
        /// <param name="Id">The Person Id.</param>
        /// <returns>No content if deleted.</returns>
        /// <response code="204">Person deleted.</response>
        /// <response code="400">Invalid Id format.</response>
        /// <response code="404">Person not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var personId = await _personService.Delete(Id);
            if (personId)
                return NoContent();
            return NotFound();
        }

        #endregion
    }
}
