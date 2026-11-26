namespace Authentication.UnitTests.Application.Models
{
    using Authentication.Application.Models;

    public class ResetPasswordModelTest : BaseTests
    {
        [Theory]
        [InlineData("11111111-1111-1111-1111-111111111111", "validToken123", "P@ssw0rd", "test@hexasystems.com", 0)] //  All Data is correct (0 errores)
        [InlineData("11111111-1111-1111-1111-111111111111", "", "P@ssw0rd", "test@hexasystems.com", 1)]  //  Token Empty (1 error esperado)
        [InlineData("11111111-1111-1111-1111-111111111111", "validToken123", "password", "test@hexasystems.com", 1)]  //  Password without special characters (1 error esperado)
        [InlineData("11111111-1111-1111-1111-111111111111", "validToken123", "P@ss1", "test@hexasystems.com", 1)]  // Password less than 8 characters (1 error esperado)
        [InlineData("11111111-1111-1111-1111-111111111111", "validToken123", "P@ssw0rd", "", 1)]  //  Email empty (1 error esperado)
        [InlineData("11111111-1111-1111-1111-111111111111", "validToken123", "P@ssw0rd", "invalid-email", 1)]  // Wrong Email (1 error esperado)
        [InlineData("11111111-1111-1111-1111-111111111111", "", "", "", 3)] //  All fields Empty (4 errores esperados)

        public void ValidateModel_ResetPassword_ReturnsErrorsNumber(Guid userId, string token, string newPassword, string email, int expectedErrors)
        {
            var request = new ResetPasswordModel
            {
                UserId = userId,
                Token = token,
                NewPassword = newPassword,
                Email = email,

            };

            var errorList = ValidateModel(request);

            Assert.Equal(expectedErrors, errorList.Count);
        }
    }
}
