namespace Authentication.IntegrationTests.Application.Services
{
    using Authentication.Application.IServices;
    using Authentication.IntegrationTests.Data;

    /// <summary>
    /// Test class to role service.
    /// </summary>
    [TestCaseOrderer("Authentication.IntegrationTests.AlphabeticalExecutionOrder", "Authentication.IntegrationTests")]
    public class RoleServiceTest : IClassFixture<SharedFixture>
    {
        #region Variables

        private SharedFixture _fixture { get; }
        private readonly IRoleService _roleService;

        #endregion

        #region Constructor

        public RoleServiceTest(SharedFixture fixture)
        {
            _fixture = fixture;
            _roleService = _fixture.RoleService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Insert a new role.
        /// </summary>
        /// <returns>A new role is expected to be inserted.</returns>
        [Fact]
        public async Task InsertRole_DataCorrect_Success()
        {
            var roleModel = TestData.CreateRoleServiceModel;

            var roleInserted = await _roleService.Insert(roleModel);

            Assert.NotNull(roleInserted);
            Assert.Equal(roleInserted.Name, roleModel.Name);
        }

        /// <summary>
        /// Update a role .
        /// </summary>
        /// <returns>A Role information is expected to be modified.</returns>
        [Fact]
        public async Task ModifyRole_DataCorrect_Success()
        {
            Guid roleId = TestData.RoleId5;
            var roleModel = await _roleService.Get(roleId);
            roleModel.Name = "Role5Modified";

            var roleModified = await _roleService.Update(roleModel);

            Assert.NotNull(roleModified);
            Assert.Equal(roleModified.Name, roleModel.Name);
        }

        /// <summary>
        /// Get paginated roles.
        /// </summary>
        /// <returns>A count between 0 and 10 items is expected.</returns>
        [Fact]
        public async Task PaginateRoles_ReturnsPaginatedRoles()
        {
            int pageSize = 10;
            int pageIndex = 0;
            string filter = "";

            var roleList = await _roleService.GetPaginated(pageSize, pageIndex, filter);

            Assert.NotNull(roleList);
            Assert.InRange(roleList.Count(), 0, 10);
        }

        /// <summary>
        /// Delete a role.
        /// </summary>
        /// <returns>True is expected. Which indicates that a Role was deleted.</returns>
        [Fact]
        public async Task RemoveRole_DataCorrect_Success()
        {
            Guid roleId = TestData.RoleId6;

            var roleDeleted = await _roleService.Delete(roleId);

            Assert.True(roleDeleted);
        }

        #endregion
    }
}
