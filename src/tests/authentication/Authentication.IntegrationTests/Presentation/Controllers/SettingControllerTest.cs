namespace Authentication.IntegrationTests.Presentation.Controllers
{
    using Authentication.Api;
    using Authentication.Application.Models;
    using Authentication.IntegrationTests.Data;
    using Newtonsoft.Json;
    using System.Net;
    using System.Text;

    /// <summary>
    /// Test class for SettingController.
    /// </summary>
    [TestCaseOrderer("Authentication.IntegrationTests.AlphabeticalExecutionOrder", "Authentication.IntegrationTests")]
    [Collection("Database collection")]
    public class SettingControllerTest : BaseControllerTest
    {
        #region Constructor

        /// <summary>
        /// Constructor to initialize Setting test.
        /// </summary>
        /// <param name="factory">Factory injection.</param>
        public SettingControllerTest(CustomWebApplicationFactory<Program> factory) : base(factory)
        {
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Update a Setting.
        /// </summary>
        /// <returns>Status code 200(OK) if the Setting's information is modified.</returns>
        [Fact]
        public async Task ModifySetting_DataCorrect_Success()
        {
            var settingEndpoint = "/api/setting";

            var getResponse = await _client.GetAsync(settingEndpoint);
            getResponse.EnsureSuccessStatusCode();
            var stringResponse = await getResponse.Content.ReadAsStringAsync();
            var settingModel = JsonConvert.DeserializeObject<SettingModel>(stringResponse);

            settingModel!.AddressEmailServer = "updatedhexasystems@gmail.com";

            var stringContent = new StringContent(JsonConvert.SerializeObject(settingModel), Encoding.UTF8, "application/json");
            var response = await _client.PutAsync(settingEndpoint, stringContent);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        #endregion
    }
}
