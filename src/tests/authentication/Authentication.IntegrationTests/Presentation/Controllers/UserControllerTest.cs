namespace Authentication.IntegrationTests.Presentation.Controllers
{
    using Authentication.Api;
    using Authentication.Application.Models;
    using Authentication.IntegrationTests.Data;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System.Net;
    using System.Text;

    /// <summary>
    /// Test class to user controller.
    /// </summary>
    [TestCaseOrderer("Authentication.IntegrationTests.AlphabeticalExecutionOrder", "Authentication.IntegrationTests")]
    [Collection("Database collection")]
    public class UserControllerTest: BaseControllerTest
    {
        #region Constructor

        /// <summary>
        /// Constructor to initialize User test.
        /// </summary>
        /// <param name="factory">Factory injection.</param>
        public UserControllerTest(CustomWebApplicationFactory<Program> factory) : base(factory)
        {
        }

        #endregion

        #region Test methods

        /// <summary>
        /// Insert a new user.
        /// </summary>
        /// <returns>Code 201 if the user is inserted.</returns>
        [Fact]
        public async Task InsertUser_DataCorrect_Success()
        {
            var userEndpoint = "/api/users";

            var userModel = TestData.CreateUserPresentationModel;

            var stringContent = new StringContent(JsonConvert.SerializeObject(userModel), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync(userEndpoint, stringContent);
            response.EnsureSuccessStatusCode();

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        /// <summary>
        /// Update a user .
        /// </summary>
        /// <returns>Status Code 201(Created) if the user's information is modified.</returns>
        [Fact]
        public async Task ModifyUser_DataCorrect_Success()
        {
            var userEndpoint = "/api/users";
            var user = TestData.User5;
            UserBOModel userModel = new UserBOModel
            {
                Id = user.Id,
                IsActive = user.IsActive,
                Email = user.Email!,
                PersonModel = new PersonModel
                {
                    Id = user.Person.Id,
                    BiometricId = user.Person.BiometricId,
                    Name = user.Person.Name,
                    LastName = user.Person.LastName,
                    NickName = user.Person.NickName,
                    CreatedBy = user.Person.CreatedBy,
                    CreatedAt = user.Person.CreatedAt
                },
                CreatedBy = user.CreatedBy,
                CreatedAt = user.CreatedAt,
                RoleId = user.RoleId
            };
            userModel.PersonModel.Name = "User8Modified";

            var stringContent = new StringContent(JsonConvert.SerializeObject(userModel), Encoding.UTF8, "application/json");
            var response = await _client.PutAsync(userEndpoint, stringContent);
            response.EnsureSuccessStatusCode();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        /// <summary>
        /// Get paginated users.
        /// </summary>
        /// <returns>A count between 1 and 10 items is expected.</returns>
        [Fact]
        public async Task PaginateUsers_ReturnsPaginatedUsers()
        {
            var userEndpoint = "/api/users?pageSize=10&pageIndex=0";

            var response = await _client.GetAsync(userEndpoint);
            response.EnsureSuccessStatusCode();
            var stringResponse = await response.Content.ReadAsStringAsync();
            var usersList = JObject.Parse(stringResponse)["users"]!.ToObject<List<RoleModel>>()!;

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.InRange(usersList.Count, 0, 10);
        }

        /// <summary>
        /// Delete a user.
        /// </summary>
        /// <returns>OK is expected. Which indicates that a user was deleted</returns>
        [Fact]
        public async Task RemoveUser_DataCorrect_Success()
        {
            var userEndpoint = "/api/users";
            Guid userId = TestData.UserId6;

            var response = await _client.DeleteAsync(userEndpoint + "/" + userId.ToString());

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        #endregion
    }
}
