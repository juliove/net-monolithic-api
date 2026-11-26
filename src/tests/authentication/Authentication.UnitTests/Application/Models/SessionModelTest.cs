namespace Authentication.UnitTests.Application.Models
{
    using Authentication.Application.Models;

    public class SessionModelTest : BaseTests
    {
        [Theory]
        [InlineData("test@hexasystems.com", "SecurePass123!", 0)] // All Data is correct.
        [InlineData("", "SecurePass123!", 1)] // Email empty 
        [InlineData("invalid-email", "SecurePass123!", 1)] // Email with wrong format.
        [InlineData("test@hexasystems.com", "", 1)] // Password empty
        [InlineData("", "", 2)] // All fields empty

        public void ValidateModel_CreateSessionModel_ReturnsErrorsNumber(string email, string password, int numberExpectedErrors)
        {
            var request = new SessionModel
            {
                Email = email,
                Password = password,

            };

            var errorList = ValidateModel(request);

            Assert.Equal(numberExpectedErrors, errorList.Count);
        }
    }
}
