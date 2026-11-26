namespace Authentication.Application.Service
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using AutoMapper;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Service class to manage the person information.
    /// </summary>
    public class PersonService : IPersonService
    {
        #region Variables

        private readonly IPersonRepository _personRepository;
        private readonly IMapper _mapper;

        #endregion

        #region Constructor

        public PersonService(IPersonRepository personRepository,
                             IMapper mapper
                            )
        {
            _personRepository = personRepository;
            _mapper = mapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets a Person by id.
        /// </summary>
        /// <param name="id">Person identifier</param>
        /// <returns>Person model</returns>
        public async Task<PersonModel> Get(Guid id)
        {
            var person = await _personRepository.Get(id);
            var personModel = _mapper.Map<PersonModel>(person);
            return personModel;
        }

        /// <summary>
        /// Gets all persons.
        /// </summary>
        /// <returns>IEnumerable Person</returns>
        public async Task<IEnumerable<PersonModel>> GetAll()
        {
            IEnumerable<Person> person = await _personRepository.GetAll();
            return person.Select(c => _mapper.Map<PersonModel>(c));
        }

        /// <summary>
        /// Get Total Count.
        /// </summary>
        public async Task<int> GetTotalCount()
        {
            return await _personRepository.GetTotalCount();
        }

        /// <summary>
        ///  Get person by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Persons list according to the page.</returns>
        public async Task<IEnumerable<PersonModel>> GetPaginated(int pageSize, int pageIndex, string filter)
        {
            IEnumerable<Person> person = await _personRepository.GetPaginated(pageSize, pageIndex, filter);
            return person.Select(c => _mapper.Map<PersonModel>(c));
        }

        /// <summary>
        /// Add new person.
        /// </summary>
        /// <param name="personModel">The Person model.</param>
        /// <returns>A PersonModel.</returns>
        public async Task<PersonModel> Insert(PersonModel personModel)
        {
            personModel.BiometricId = Guid.NewGuid().ToString();
            Person person = _mapper.Map<Person>(personModel);
            string errors = await _validatePerson(person, true);

            if (errors != "")
                throw new ValidationException(errors);

            var userResult = await _personRepository.Insert(person);
            personModel.Id = userResult.Id;
            return personModel;
        }

        /// <summary>
        /// Update a Person.
        /// </summary>
        /// <param name="personModel">The Person Model.</param>
        /// <returns>A PersonModel.</returns>
        public async Task<PersonModel> Update(PersonModel personModel)
        {
            var personEntity = await _personRepository.Get(personModel.Id);
            string errors = await _validatePerson(personEntity, false);

            if (errors != "")
                throw new ValidationException(errors);

            _mapper.Map(personModel, personEntity);
            await _personRepository.Update(personEntity);
            return personModel;
        }

        /// <summary>
        /// Remove a person by identifier.
        /// </summary>
        /// <param name="id">Person identifier</param>
        /// <returns>True if the person is delete</returns>
        public async Task<bool> Delete(Guid id)
        {
            var person = await _personRepository.Get(id);
            if (person == null)
                return false;
            await _personRepository.Delete(person);
            return true;
        }

        #endregion Methods

        #region Private Methods

        /// <summary>
        /// Validate person model.
        /// </summary>
        /// <param name="person">Person entity</param>
        /// <param name="isNew">Indicate if person is new</param>
        /// <returns>Errors list</returns>
        private async Task<string> _validatePerson(Person person, bool isNew)
        {
            List<string> errors = new List<string>();
            if (isNew)
            {
                var personEntity = await _personRepository.GetByBiometricId(person.BiometricId!);
                if (personEntity is not null)
                    errors.Add("PersonExists");
            }
            else
            {
                var personEntity = await _personRepository.Get(person.Id);
                if (personEntity is null)
                    errors.Add("PersonNotExists");
            }

            return errors.Any() ? errors.Aggregate((c, n) => c + "*" + n) : "";
        }

        #endregion
    }
}
