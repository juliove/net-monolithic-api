namespace Authentication.UnitTests.Application.Services
{
    using Authentication.Application.IServices;
    using Authentication.Application.Service;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using Authentication.UnitTests.Application.Helpers;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;
    using Microsoft.Extensions.Options;
    using Moq;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Threading.Tasks;
    using Xunit;

    public class UserServiceTest
    {
        private static readonly IMapper Mapper = new ServiceCollection()
            .AddAutoMapper(cfg => cfg.AddProfile<Authentication.Application.Mapping.Mapping>())
            .AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance)
            .BuildServiceProvider()
            .GetRequiredService<IMapper>();

        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IPersonRepository> _mockPersonRepository;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly Mock<IPasswordHasher<UserBO>> _mockPasswordHasher;
        private readonly Mock<UserManager<UserBO>> _mockUserManager;
        private readonly IUserService _userService;

        public UserServiceTest()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockPersonRepository = new Mock<IPersonRepository>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockPasswordHasher = new Mock<IPasswordHasher<UserBO>>();

            var store = new Mock<IUserStore<UserBO>>();
            _mockUserManager = new Mock<UserManager<UserBO>>(
                store.Object,
                new Mock<IOptions<IdentityOptions>>().Object,
                _mockPasswordHasher.Object,
                null!,
                null!,
                new Mock<ILookupNormalizer>().Object,
                new Mock<IdentityErrorDescriber>().Object,
                null!,
                new Mock<ILogger<UserManager<UserBO>>>().Object);

            _userService = new UserService(
                _mockUserRepository.Object,
                _mockPersonRepository.Object,
                _mockHttpContextAccessor.Object,
                _mockPasswordHasher.Object,
                _mockUserManager.Object,
                Mapper
            );
        }

        #region Get Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Get")]
        public async Task Get_Found_ReturnsUserBOModel()
        {
            var userId = Guid.NewGuid();
            var user = ServiceHelper.CreateTestUserBO(userId);
            _mockUserRepository.Setup(r => r.Get(userId)).ReturnsAsync(user);

            var result = await _userService.Get(userId);

            Assert.NotNull(result);
            Assert.Equal(userId, result.Id);
            _mockUserRepository.Verify(r => r.Get(userId), Times.Once);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Get")]
        public async Task Get_NotFound_ThrowsValidationException()
        {
            var userId = Guid.NewGuid();
            _mockUserRepository.Setup(r => r.Get(userId))
                .ThrowsAsync(new ValidationException("Value cannot be null. (Parameter 'entity')"));

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _userService.Get(userId));

            Assert.Contains("Value cannot be null", exception.Message);
        }

        #endregion

        #region GetAll Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetAll")]
        public async Task GetAll_ReturnsUserBOModels()
        {
            var users = new List<UserBO>
            {
                ServiceHelper.CreateTestUserBO(),
                ServiceHelper.CreateTestUserBO()
            };
            _mockUserRepository.Setup(r => r.GetAll()).ReturnsAsync(users);

            var result = await _userService.GetAll();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetAll")]
        public async Task GetAll_Empty_ReturnsEmptyList()
        {
            _mockUserRepository.Setup(r => r.GetAll()).ReturnsAsync(new List<UserBO>());

            var result = await _userService.GetAll();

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
            _mockUserRepository.Setup(r => r.GetTotalCount()).ReturnsAsync(3);

            var result = await _userService.GetTotalCount();

            Assert.Equal(3, result);
        }

        #endregion

        #region GetAllPaginated Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetAllPaginated")]
        public async Task GetAllPaginated_ReturnsUserBOModels()
        {
            var users = new List<UserBO> { ServiceHelper.CreateTestUserBO() };
            _mockUserRepository.Setup(r => r.GetPaginated(10, 0, "", "", "", "")).ReturnsAsync(users);

            var result = await _userService.GetAllPaginated(10, 0, "", "", "", "");

            Assert.NotNull(result);
            Assert.Single(result);
        }

        #endregion

        #region Insert Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Insert")]
        public async Task Insert_DuplicateUserName_ThrowsValidationException()
        {
            var userModel = ServiceHelper.CreateTestUserBOModel(email: "existing@test.com");
            _mockUserRepository.Setup(r => r.GetByUserName(It.IsAny<string>())).ReturnsAsync(true);

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _userService.Insert(userModel));

            Assert.Contains("UserNameExists", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Insert")]
        public async Task Insert_DuplicateEmail_ThrowsValidationException()
        {
            var userModel = ServiceHelper.CreateTestUserBOModel(email: "existing@test.com");
            _mockUserRepository.Setup(r => r.GetByUserName(It.IsAny<string>())).ReturnsAsync(false);
            _mockUserRepository.Setup(r => r.GetByEmail(It.IsAny<string>())).ReturnsAsync(ServiceHelper.CreateTestUserBO());

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _userService.Insert(userModel));

            Assert.Contains("EmailExists", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Insert")]
        public async Task Insert_CreatorNotExists_ThrowsValidationException()
        {
            var userModel = ServiceHelper.CreateTestUserBOModel(email: "new@test.com");
            _mockUserRepository.Setup(r => r.GetByUserName(It.IsAny<string>())).ReturnsAsync(false);
            _mockUserRepository.Setup(r => r.GetByEmail(It.IsAny<string>())).ReturnsAsync((UserBO)null!);
            _mockUserRepository.Setup(r => r.GetByEmail(userModel.CreatedBy!)).ReturnsAsync((UserBO)null!);

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _userService.Insert(userModel));

            Assert.Contains("CreatorNotExists", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Insert")]
        public async Task Insert_Success_ReturnsUserBOModel()
        {
            var userModel = ServiceHelper.CreateTestUserBOModel(email: "newuser@test.com");
            _mockUserRepository.Setup(r => r.GetByUserName(It.IsAny<string>())).ReturnsAsync(false);
            _mockUserRepository.Setup(r => r.GetByEmail(It.IsAny<string>())).ReturnsAsync((UserBO)null!);
            _mockUserRepository.Setup(r => r.GetByEmail(userModel.CreatedBy!)).ReturnsAsync(ServiceHelper.CreateTestUserBO());
            _mockPersonRepository.Setup(r => r.GetByBiometricId(It.IsAny<string>())).ReturnsAsync((Person)null!);

            var userEntity = Mapper.Map<UserBO>(userModel);
            _mockUserRepository.Setup(r => r.Insert(It.IsAny<UserBO>())).ReturnsAsync(userEntity);

            var result = await _userService.Insert(userModel);

            Assert.NotNull(result);
            _mockUserRepository.Verify(r => r.Insert(It.IsAny<UserBO>()), Times.Once);
        }

        #endregion

        #region Update Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Update")]
        public async Task Update_DuplicateEmail_ThrowsValidationException()
        {
            var userModel = ServiceHelper.CreateTestUserBOModel(email: "taken@test.com");
            var userEntity = ServiceHelper.CreateTestUserBO(userModel.Id, "original@test.com");
            var otherUser = ServiceHelper.CreateTestUserBO(Guid.NewGuid(), "taken@test.com");

            _mockUserRepository.Setup(r => r.Get(userModel.Id)).ReturnsAsync(userEntity);
            _mockUserRepository.Setup(r => r.GetByEmail("taken@test.com")).ReturnsAsync(otherUser);

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _userService.Update(userModel));

            Assert.Contains("EmailExists", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Update")]
        public async Task Update_Success_ReturnsUserBOModel()
        {
            var userModel = ServiceHelper.CreateTestUserBOModel(email: "updated@test.com");
            var userEntity = ServiceHelper.CreateTestUserBO(userModel.Id, "original@test.com");

            _mockUserRepository.Setup(r => r.Get(userModel.Id)).ReturnsAsync(userEntity);
            _mockUserRepository.Setup(r => r.GetByEmail("updated@test.com")).ReturnsAsync(userEntity);

            var result = await _userService.Update(userModel);

            Assert.NotNull(result);
            _mockUserRepository.Verify(r => r.Update(It.IsAny<UserBO>()), Times.Once);
        }

        #endregion

        #region Delete Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Delete")]
        public async Task Delete_NotFound_ReturnsFalse()
        {
            var userId = Guid.NewGuid();
            _mockUserRepository.Setup(r => r.Get(userId)).ReturnsAsync((UserBO)null!);

            var result = await _userService.Delete(userId);

            Assert.False(result);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Delete")]
        public async Task Delete_Success_ReturnsTrue()
        {
            var userId = Guid.NewGuid();
            var user = ServiceHelper.CreateTestUserBO(userId);
            _mockUserRepository.Setup(r => r.Get(userId)).ReturnsAsync(user);

            var result = await _userService.Delete(userId);

            Assert.True(result);
            _mockUserRepository.Verify(r => r.Delete(user), Times.Once);
        }

        #endregion
    }
}
