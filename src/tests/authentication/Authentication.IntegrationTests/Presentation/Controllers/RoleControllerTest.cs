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
    /// Test class to Role controller.
    /// </summary>
    [TestCaseOrderer("Authentication.IntegrationTests.AlphabeticalExecutionOrder", "Authentication.IntegrationTests")]
    [Collection("Database collection")]
    public class RoleControllerTest : BaseControllerTest
    {
        #region Constructor

        /// <summary>
        /// Constructor to initialize Role test.
        /// </summary>
        /// <param name="factory">Factory injection.</param>
        public RoleControllerTest(CustomWebApplicationFactory<Program> factory) : base(factory)
        {
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Insert a new Role.
        /// </summary>
        /// <returns>Status Code 201(Created) if the Role is inserted.</returns>
        [Fact]
        public async Task InsertRole_DataCorrect_Success()
        {
            var roleEndpoint = "/api/roles";
            var roleModel = TestData.CreateRolePresentationModel;

            var stringContent = new StringContent(JsonConvert.SerializeObject(roleModel), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync(roleEndpoint, stringContent);
            response.EnsureSuccessStatusCode();

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        /// <summary>
        /// Update a Role .
        /// </summary>
        /// <returns>Status code 200(OK) if the Role's information is modified.</returns>
        [Fact]
        public async Task ModifyRole_DataCorrect_Success()
        {
            var roleEndpoint = "/api/roles";
            var role = TestData.Role11;
            RoleModel roleModel = new RoleModel
            {
                Id = role.Id,
                IsActive = role.IsActive,
                CreatedBy = role.CreatedBy,
                CreatedAt = role.CreatedAt,
                Code = role.Code,
                Name = role.Name!,
                RuleActions = new List<RuleActionModel>()
            };
            roleModel.Name = "AdminModified";

            var stringContent = new StringContent(JsonConvert.SerializeObject(roleModel), Encoding.UTF8, "application/json");
            var response = await _client.PutAsync(roleEndpoint, stringContent);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        /// <summary>
        /// Get paginated Roles.
        /// </summary>
        /// <returns>Status code 200(OK) and a count between 0 and 10 items are expected.</returns>
        [Fact]
        public async Task PaginateRoles_ReturnsPaginatedRoles()
        {
            var roleEndpoint = "/api/roles?pageSize=10&pageIndex=0";

            var response = await _client.GetAsync(roleEndpoint);
            response.EnsureSuccessStatusCode();
            var stringResponse = await response.Content.ReadAsStringAsync();
            var roles = JObject.Parse(stringResponse)["roles"]!.ToObject<List<RoleModel>>()!;

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.InRange(roles.Count, 0, 10);
        }

        /// <summary>
        /// Delete a Role.
        /// </summary>
        /// <returns>Status code 204(NoContent) is expected. Which indicates that a Role was deleted</returns>
        [Fact]
        public async Task RemoveRole_DataCorrect_Success()
        {
            var roleEndpoint = "/api/roles";
            Guid roleId = TestData.RoleId12;

            var response = await _client.DeleteAsync(roleEndpoint + "/" + roleId.ToString());

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        #endregion
    }
}
