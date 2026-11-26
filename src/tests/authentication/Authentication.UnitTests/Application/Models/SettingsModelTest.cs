namespace Authentication.UnitTests.Application.Models
{
    using System.ComponentModel.DataAnnotations;
    using Authentication.Application.Models;

    public class SettingModelTest : BaseTests
    {
        [Theory]
        [InlineData("smtp.example.com", "password123", "mail.example.com", 587, 20, 0)] // All Data Correct
        [InlineData("", "password123", "mail.example.com", 587, 20, 1)] // Empty Email Address.
        [InlineData("smtp.example.com", "", "mail.example.com", 587, 20, 1)] // Empty Password
        [InlineData("smtp.example.com", "password123", "", 587, 20, 1)] // Empty Host.
        [InlineData("", "", "", 587, 20, 3)] // All Email fields empty
        public void ValidateModel_SettingModel_ReturnsErrorsNumber(
            string addressEmailServer, string passwordEmailServer, string hostEmailServer, int portEmailServer, int globalProfitRate, int numberExpectedErrors)
        {
            var request = new SettingModel
            {
                AddressEmailServer = addressEmailServer,
                PasswordEmailServer = passwordEmailServer,
                HostEmailServer = hostEmailServer,
                PortEmailServer = portEmailServer,
                GlobalProfitRate = globalProfitRate
            };

            var errorList = ValidateModel(request);

            Assert.Equal(numberExpectedErrors, errorList.Count);
        }
    }
}