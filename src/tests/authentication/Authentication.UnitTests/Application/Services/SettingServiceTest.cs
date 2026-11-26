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
    using System.ComponentModel.DataAnnotations;
    using System.Threading.Tasks;
    using Xunit;

    public class SettingServiceTest
    {
        private static readonly IMapper Mapper = new ServiceCollection()
            .AddAutoMapper(cfg => cfg.AddProfile<Authentication.Application.Mapping.Mapping>())
            .AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance)
            .BuildServiceProvider()
            .GetRequiredService<IMapper>();

        private readonly Mock<ISettingRepository> _mockSettingRepository;
        private readonly ISettingService _settingService;

        public SettingServiceTest()
        {
            _mockSettingRepository = new Mock<ISettingRepository>();
            _settingService = new SettingService(_mockSettingRepository.Object, Mapper);
        }

        #region Get Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Get")]
        public async Task Get_ReturnsSettingModel()
        {
            var setting = ServiceHelper.CreateTestSetting();
            _mockSettingRepository.Setup(r => r.GetUnique()).ReturnsAsync(setting);

            var result = await _settingService.Get();

            Assert.NotNull(result);
            Assert.Equal(setting.AddressEmailServer, result.AddressEmailServer);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Get")]
        public async Task Get_NotFound_ThrowsValidationException()
        {
            _mockSettingRepository.Setup(r => r.GetUnique())
                .ThrowsAsync(new ValidationException("Value cannot be null. (Parameter 'entity')"));

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _settingService.Get());

            Assert.Contains("Value cannot be null", exception.Message);
        }

        #endregion

        #region Update Tests

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Update")]
        public async Task Update_NotFound_ThrowsValidationException()
        {
            var settingModel = ServiceHelper.CreateTestSettingModel();
            _mockSettingRepository.Setup(r => r.Get(settingModel.Id))
                .ThrowsAsync(new ValidationException("Value cannot be null. (Parameter 'entity')"));

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _settingService.Update(settingModel));

            Assert.Contains("Value cannot be null", exception.Message);
        }

        [Fact]
        [Trait("Category", "Service")]
        [Trait("Method", "Update")]
        public async Task Update_Success_ReturnsSettingModel()
        {
            var settingModel = ServiceHelper.CreateTestSettingModel();
            var settingEntity = ServiceHelper.CreateTestSetting(settingModel.Id);

            _mockSettingRepository.Setup(r => r.Get(settingModel.Id)).ReturnsAsync(settingEntity);

            var result = await _settingService.Update(settingModel);

            Assert.NotNull(result);
            _mockSettingRepository.Verify(r => r.Update(It.IsAny<Setting>()), Times.Once);
        }

        #endregion
    }
}
