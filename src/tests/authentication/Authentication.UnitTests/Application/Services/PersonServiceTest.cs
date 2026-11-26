namespace Authentication.UnitTests.Application.Services
{
    using Authentication.Application.IServices;
    using Authentication.Application.Service;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using Authentication.UnitTests.Application.Helpers;
    using AutoMapper;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;
    using Moq;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Threading.Tasks;
    using Xunit;

    public class PersonServiceTest
    {
        private static readonly IMapper Mapper = new ServiceCollection()
            .AddAutoMapper(cfg => cfg.AddProfile<Authentication.Application.Mapping.Mapping>())
            .AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance)
            .BuildServiceProvider()
            .GetRequiredService<IMapper>();

        private readonly Mock<IPersonRepository> _mockPersonRepository;
        private readonly IPersonService _personService;

        public PersonServiceTest()
        {
            _mockPersonRepository = new Mock<IPersonRepository>();
            _personService = new PersonService(_mockPersonRepository.Object, Mapper);
        }

        #region Get Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Get")]
        public async Task Get_Found_ReturnsPersonModel()
        {
            var personId = Guid.NewGuid();
            var person = ServiceHelper.CreateTestPerson(personId);
            _mockPersonRepository.Setup(r => r.Get(personId)).ReturnsAsync(person);

            var result = await _personService.Get(personId);

            Assert.NotNull(result);
            Assert.Equal(personId, result.Id);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Get")]
        public async Task Get_NotFound_ThrowsValidationException()
        {
            var personId = Guid.NewGuid();
            _mockPersonRepository.Setup(r => r.Get(personId))
                .ThrowsAsync(new ValidationException("Value cannot be null. (Parameter 'entity')"));

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _personService.Get(personId));

            Assert.Contains("Value cannot be null", exception.Message);
        }

        #endregion

        #region GetAll Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetAll")]
        public async Task GetAll_ReturnsPersonModels()
        {
            var persons = new List<Person>
            {
                ServiceHelper.CreateTestPerson(),
                ServiceHelper.CreateTestPerson()
            };
            _mockPersonRepository.Setup(r => r.GetAll()).ReturnsAsync(persons);

            var result = await _personService.GetAll();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetAll")]
        public async Task GetAll_Empty_ReturnsEmptyList()
        {
            _mockPersonRepository.Setup(r => r.GetAll()).ReturnsAsync(new List<Person>());

            var result = await _personService.GetAll();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetTotalCount Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetTotalCount")]
        public async Task GetTotalCount_ReturnsCount()
        {
            _mockPersonRepository.Setup(r => r.GetTotalCount()).ReturnsAsync(10);

            var result = await _personService.GetTotalCount();

            Assert.Equal(10, result);
        }

        #endregion

        #region GetPaginated Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetPaginated")]
        public async Task GetPaginated_ReturnsPersonModels()
        {
            var persons = new List<Person> { ServiceHelper.CreateTestPerson() };
            _mockPersonRepository.Setup(r => r.GetPaginated(10, 0, "")).ReturnsAsync(persons);

            var result = await _personService.GetPaginated(10, 0, "");

            Assert.NotNull(result);
            Assert.Single(result);
        }

        #endregion

        #region Insert Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Insert")]
        public async Task Insert_DuplicateBiometricId_ThrowsValidationException()
        {
            var personModel = ServiceHelper.CreateTestPersonModel();
            var existingPerson = ServiceHelper.CreateTestPerson();
            _mockPersonRepository.Setup(r => r.GetByBiometricId(It.IsAny<string>())).ReturnsAsync(existingPerson);

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _personService.Insert(personModel));

            Assert.Contains("PersonExists", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Insert")]
        public async Task Insert_Success_ReturnsPersonModel()
        {
            var personModel = ServiceHelper.CreateTestPersonModel();
            var person = Mapper.Map<Person>(personModel);

            _mockPersonRepository.Setup(r => r.GetByBiometricId(It.IsAny<string>())).ReturnsAsync((Person)null!);
            _mockPersonRepository.Setup(r => r.Insert(It.IsAny<Person>())).ReturnsAsync(person);

            var result = await _personService.Insert(personModel);

            Assert.NotNull(result);
            _mockPersonRepository.Verify(r => r.Insert(It.IsAny<Person>()), Times.Once);
        }

        #endregion

        #region Update Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Update")]
        public async Task Update_NotFound_ThrowsValidationException()
        {
            var personModel = ServiceHelper.CreateTestPersonModel();
            _mockPersonRepository.Setup(r => r.Get(personModel.Id))
                .ThrowsAsync(new ValidationException("Value cannot be null. (Parameter 'entity')"));

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _personService.Update(personModel));

            Assert.Contains("Value cannot be null", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Update")]
        public async Task Update_Success_ReturnsPersonModel()
        {
            var personModel = ServiceHelper.CreateTestPersonModel();
            var personEntity = ServiceHelper.CreateTestPerson(personModel.Id);

            _mockPersonRepository.Setup(r => r.Get(personModel.Id)).ReturnsAsync(personEntity);

            var result = await _personService.Update(personModel);

            Assert.NotNull(result);
            _mockPersonRepository.Verify(r => r.Update(It.IsAny<Person>()), Times.Once);
        }

        #endregion

        #region Delete Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Delete")]
        public async Task Delete_NotFound_ReturnsFalse()
        {
            var personId = Guid.NewGuid();
            _mockPersonRepository.Setup(r => r.Get(personId)).ReturnsAsync((Person)null!);

            var result = await _personService.Delete(personId);

            Assert.False(result);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Delete")]
        public async Task Delete_Success_ReturnsTrue()
        {
            var personId = Guid.NewGuid();
            var person = ServiceHelper.CreateTestPerson(personId);
            _mockPersonRepository.Setup(r => r.Get(personId)).ReturnsAsync(person);

            var result = await _personService.Delete(personId);

            Assert.True(result);
            _mockPersonRepository.Verify(r => r.Delete(person), Times.Once);
        }

        #endregion
    }
}
