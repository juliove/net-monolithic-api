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

    public class RoleServiceTest
    {
        private static readonly IMapper Mapper = new ServiceCollection()
            .AddAutoMapper(cfg => cfg.AddProfile<Authentication.Application.Mapping.Mapping>())
            .AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance)
            .BuildServiceProvider()
            .GetRequiredService<IMapper>();

        private readonly Mock<IRoleRepository> _mockRoleRepository;
        private readonly IRoleService _roleService;

        public RoleServiceTest()
        {
            _mockRoleRepository = new Mock<IRoleRepository>();
            _roleService = new RoleService(_mockRoleRepository.Object, Mapper);
        }

        #region Get Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Get")]
        public async Task Get_Found_ReturnsRoleModel()
        {
            var roleId = Guid.NewGuid();
            var role = ServiceHelper.CreateTestRole(roleId, "Admin", "ADMIN");
            _mockRoleRepository.Setup(r => r.Get(roleId)).ReturnsAsync(role);

            var result = await _roleService.Get(roleId);

            Assert.NotNull(result);
            Assert.Equal(roleId, result.Id);
            Assert.Equal("Admin", result.Name);
            _mockRoleRepository.Verify(r => r.Get(roleId), Times.Once);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Get")]
        public async Task Get_NotFound_ThrowsValidationException()
        {
            var roleId = Guid.NewGuid();
            _mockRoleRepository.Setup(r => r.Get(roleId))
                .ThrowsAsync(new ValidationException("Value cannot be null. (Parameter 'entity')"));

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _roleService.Get(roleId));

            Assert.Contains("Value cannot be null", exception.Message);
            _mockRoleRepository.Verify(r => r.Get(roleId), Times.Once);
        }

        #endregion

        #region GetAll Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetAll")]
        public async Task GetAll_ReturnsRoleModels()
        {
            var roles = new List<Role>
            {
                ServiceHelper.CreateTestRole(name: "Role1", code: "ROLE1"),
                ServiceHelper.CreateTestRole(name: "Role2", code: "ROLE2")
            };
            _mockRoleRepository.Setup(r => r.GetAll()).ReturnsAsync(roles);

            var result = await _roleService.GetAll();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockRoleRepository.Verify(r => r.GetAll(), Times.Once);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetAll")]
        public async Task GetAll_Empty_ReturnsEmptyList()
        {
            _mockRoleRepository.Setup(r => r.GetAll()).ReturnsAsync(new List<Role>());

            var result = await _roleService.GetAll();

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
            _mockRoleRepository.Setup(r => r.GetTotalCount()).ReturnsAsync(5);

            var result = await _roleService.GetTotalCount();

            Assert.Equal(5, result);
        }

        #endregion

        #region GetPaginated Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "GetPaginated")]
        public async Task GetPaginated_ReturnsRoleModels()
        {
            var roles = new List<Role> { ServiceHelper.CreateTestRole() };
            _mockRoleRepository.Setup(r => r.GetPaginated(10, 0, "", null)).ReturnsAsync(roles);

            var result = await _roleService.GetPaginated(10, 0, "");

            Assert.NotNull(result);
            Assert.Single(result);
            _mockRoleRepository.Verify(r => r.GetPaginated(10, 0, "", null), Times.Once);
        }

        #endregion

        #region Insert Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Insert")]
        public async Task Insert_DuplicateName_ThrowsValidationException()
        {
            var roleModel = ServiceHelper.CreateTestRoleModel(name: "Admin", code: "ADMIN");
            var existingRole = ServiceHelper.CreateTestRole(name: "Admin", code: "ADMIN");
            _mockRoleRepository.Setup(r => r.GetByRoleName("Admin")).ReturnsAsync(existingRole);

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _roleService.Insert(roleModel));

            Assert.Contains("NameExists", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Insert")]
        public async Task Insert_DuplicateCode_ThrowsValidationException()
        {
            var roleModel = ServiceHelper.CreateTestRoleModel(name: "NewRole", code: "EXISTING");
            _mockRoleRepository.Setup(r => r.GetByRoleName("NewRole")).ReturnsAsync((Role)null!);
            var existingRole = ServiceHelper.CreateTestRole(name: "Existing", code: "EXISTING");
            _mockRoleRepository.Setup(r => r.GetByRoleCode("EXISTING")).ReturnsAsync(existingRole);

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _roleService.Insert(roleModel));

            Assert.Contains("CodeExists", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Insert")]
        public async Task Insert_Success_ReturnsRoleModel()
        {
            var roleId = Guid.NewGuid();
            var roleModel = ServiceHelper.CreateTestRoleModel(id: roleId, name: "NewRole", code: "NEWROLE");
            var role = Mapper.Map<Role>(roleModel);

            _mockRoleRepository.Setup(r => r.GetByRoleName("NewRole")).ReturnsAsync((Role)null!);
            _mockRoleRepository.Setup(r => r.GetByRoleCode("NEWROLE")).ReturnsAsync((Role)null!);
            _mockRoleRepository.Setup(r => r.Insert(It.IsAny<Role>())).ReturnsAsync(role);

            var result = await _roleService.Insert(roleModel);

            Assert.NotNull(result);
            Assert.Equal(roleId, result.Id);
            _mockRoleRepository.Verify(r => r.Insert(It.IsAny<Role>()), Times.Once);
        }

        #endregion

        #region Update Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Update")]
        public async Task Update_DuplicateName_ThrowsValidationException()
        {
            var roleModel = ServiceHelper.CreateTestRoleModel(name: "UpdatedRole", code: "UPDATED");
            var roleEntity = ServiceHelper.CreateTestRole(roleModel.Id, "Original", "ORIGINAL");
            var otherRole = ServiceHelper.CreateTestRole(name: "UpdatedRole", code: "OTHER");

            _mockRoleRepository.Setup(r => r.Get(roleModel.Id)).ReturnsAsync(roleEntity);
            _mockRoleRepository.Setup(r => r.GetByRoleName("UpdatedRole")).ReturnsAsync(otherRole);

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _roleService.Update(roleModel));

            Assert.Contains("NameExists", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Update")]
        public async Task Update_Success_ReturnsRoleModel()
        {
            var roleModel = ServiceHelper.CreateTestRoleModel(name: "Updated", code: "UPDATED");
            var roleEntity = ServiceHelper.CreateTestRole(roleModel.Id, "Original", "ORIGINAL");

            _mockRoleRepository.Setup(r => r.Get(roleModel.Id)).ReturnsAsync(roleEntity);
            _mockRoleRepository.Setup(r => r.GetByRoleName("Updated")).ReturnsAsync(roleEntity);
            _mockRoleRepository.Setup(r => r.GetByRoleCode("UPDATED")).ReturnsAsync(roleEntity);

            var result = await _roleService.Update(roleModel);

            Assert.NotNull(result);
            Assert.Equal("Updated", result.Name);
            _mockRoleRepository.Verify(r => r.Update(It.IsAny<Role>()), Times.Once);
        }

        #endregion

        #region Delete Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Delete")]
        public async Task Delete_NotFound_ReturnsFalse()
        {
            var roleId = Guid.NewGuid();
            _mockRoleRepository.Setup(r => r.Get(roleId)).ReturnsAsync((Role)null!);

            var result = await _roleService.Delete(roleId);

            Assert.False(result);
            _mockRoleRepository.Verify(r => r.Get(roleId), Times.Once);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Delete")]
        public async Task Delete_RoleInUse_ThrowsValidationException()
        {
            var roleId = Guid.NewGuid();
            var role = ServiceHelper.CreateTestRole(roleId);
            role.Users = new List<UserBO> { ServiceHelper.CreateTestUserBO() };
            _mockRoleRepository.Setup(r => r.Get(roleId)).ReturnsAsync(role);

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _roleService.Delete(roleId));

            Assert.Contains("RoleInUse", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Delete")]
        public async Task Delete_Success_ReturnsTrue()
        {
            var roleId = Guid.NewGuid();
            var role = ServiceHelper.CreateTestRole(roleId);
            _mockRoleRepository.Setup(r => r.Get(roleId)).ReturnsAsync(role);

            var result = await _roleService.Delete(roleId);

            Assert.True(result);
            _mockRoleRepository.Verify(r => r.Delete(role), Times.Once);
        }

        #endregion
    }
}
