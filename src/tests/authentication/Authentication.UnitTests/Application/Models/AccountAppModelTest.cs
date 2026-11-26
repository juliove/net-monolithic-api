namespace Authentication.UnitTests.Application.Models
{

    using Authentication.Application.Models;

    public class AccountAppModelTest : BaseTests
    {
        [Theory]
        [InlineData("testuser", "test@hexasystems.com", "validToken", true, "2025-01-01T00:00:00Z", 1000, true, 0)] // All Data is Correct
        [InlineData("", "test@hexasystems.com", "validToken", true, "2025-01-01T00:00:00Z", 1000, true, 1)] // UserName empty
        [InlineData("testuser", "", "validToken", true, "2025-01-01T00:00:00Z", 1000, true, 1)] // Email empty
        [InlineData("testuser", "invalid-email", "validToken", true, "2025-01-01T00:00:00Z", 1000, true, 1)] // Wrong Email format
        [InlineData("testuser", "test@hexasystems.com", "", true, "2025-01-01T00:00:00Z", 1000, true, 1)] // Token empty.
        [InlineData("testuser", "test@hexasystems.com", "validToken", true, "", 1000, true, 1)] // Expiration empty.
        [InlineData("testuser", "test@hexasystems.com", "validToken", true, "2025-01-01T00:00:00Z", -1, true, 1)] // ExpirationMS negative.
        [InlineData("testuser", "test@hexasystems.com", "validToken", true, "2025-01-01T00:00:00Z", 1000, false, 1)] // Validating without user

        public void ValidateModel_CreateAccountAppModel_ReturnsErrorsNumber(string userName, string email, string token, bool rememberMe, string expiration, double expirationMS, bool hasUser, int numberExpectedErrors)
        {
            var request = new AccountAppModel
            {
                UserName = userName,
                Email = email,
                Token = token,
                RememberMe = rememberMe,
                Expiration = expiration,
                ExpirationMS = expirationMS,
                User = hasUser
                    ? new UserAppModel
                    {
                        Id = Guid.NewGuid(),
                        Email = email,
                        UserName = userName
                    }
                    : null!
            };

            var errorList = ValidateModel(request);

            Assert.Equal(numberExpectedErrors, errorList.Count);
        }
    }
}
