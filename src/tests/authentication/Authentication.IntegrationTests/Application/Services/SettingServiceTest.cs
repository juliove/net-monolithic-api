namespace Authentication.IntegrationTests.Application.Services
{
    using Authentication.Application.IServices;

    /// <summary>
    /// Test class for Setting service.
    /// </summary>
    [TestCaseOrderer("Authentication.IntegrationTests.AlphabeticalExecutionOrder", "Authentication.IntegrationTests")]
    public class SettingServiceTest : IClassFixture<SharedFixture>
    {
        #region Variables

        private SharedFixture _fixture { get; }
        private readonly ISettingService _settingService;

        #endregion

        #region Constructor

        public SettingServiceTest(SharedFixture fixture)
        {
            _fixture = fixture;
            _settingService = _fixture.SettingService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Update a setting.
        /// </summary>
        /// <returns>A setting information is expected to be modified.</returns>
        [Fact]
        public async Task ModifySetting_DataCorrect_Success()
        {
            var settingModel = await _settingService.Get();
            settingModel.AddressEmailServer = "updatedhexasystems@gmail.com";

            var settingModified = await _settingService.Update(settingModel);

            Assert.NotNull(settingModified);
            Assert.Equal("updatedhexasystems@gmail.com", settingModified.AddressEmailServer);
        }
        #endregion
    }
}
