namespace Authentication.IntegrationTests.Application.Services
{
    using Authentication.Application.IServices;
    using Authentication.IntegrationTests.Data;
    using System.Linq;

    /// <summary>
    /// Test class to user service.
    /// </summary>
    [TestCaseOrderer("Authentication.IntegrationTests.AlphabeticalExecutionOrder", "Authentication.IntegrationTests")]
    public class UserServiceTest : IClassFixture<SharedFixture>
    {
        #region Variables

        private SharedFixture _fixture { get; }
        private readonly IUserService _userService;

        #endregion

        #region Constructor

        public UserServiceTest(SharedFixture fixture)
        {
            _fixture = fixture;
            _userService = _fixture.UserService;
        }

        #endregion

        #region Methods


        /// <summary>
        /// Insert a new user.
        /// </summary>
        /// <returns>A new user is expected to be inserted.</returns>
        [Fact]
        public async Task InsertUser_DataCorrect_Success()
        {
            var userModel = TestData.CreateUserServiceModel;

            var userInserted = await _userService.Insert(userModel);

            Assert.NotNull(userInserted);
            Assert.Equal(userInserted.PersonModel.Name, userModel.PersonModel.Name);
        }

        /// <summary>
        /// Update a user .
        /// </summary>
        /// <returns>A user's information is expected to be modified.</returns>
        [Fact]
        public async Task ModifyUser_DataCorrect_Success()
        {
            Guid roleId = TestData.UserId3;
            var userModel = await _userService.Get(roleId);
            userModel.PersonModel.Name = "TechModified";

            var userModified = await _userService.Update(userModel);

            Assert.NotNull(userModified);
            Assert.Equal(userModified.PersonModel.Name, userModel.PersonModel.Name);
        }

        /// <summary>
        /// Get paginated users.
        /// </summary>
        /// <returns>A count between 0 and 10 items is expected.</returns>
        [Fact]
        public async Task PaginateUsers_ReturnsPaginatedUsers()
        {
            int pageSize = 10;
            int pageIndex = 0;
            string filter = "", status = "", role = "", personId = "";

            var userList = await _userService.GetAllPaginated(pageSize, pageIndex, filter, role, status, personId);

            Assert.NotNull(userList);
            Assert.InRange(userList.Count(), 0, 10);
        }

        /// <summary>
        /// Delete a user.
        /// </summary>
        /// <returns>True is expected. Which indicates that a user was deleted</returns>
        [Fact]
        public async Task RemoveUser_DataCorrect_Success()
        {
            Guid roleId = TestData.UserId4;

            var userDeleted = await _userService.Delete(roleId);

            Assert.True(userDeleted);
        }

        #endregion
    }
}
