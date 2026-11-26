namespace Authentication.UnitTests.Application.Models
{
    using System.ComponentModel.DataAnnotations;
    using Authentication.Application.Models;

    public class ChangePasswordModelTest : BaseTests
    {
        [Theory]
        [InlineData("4d64e5c7-75b5-4eeb-8721-5f14c7f2d631", "currentPass*1", "newPass*1", 0)] // All data valid: 0 errors expected
        [InlineData("4d64e5c7-75b5-4eeb-8721-5f14c7f2d631", "", "newPass*1", 1)] // CurrentPassword empty
        [InlineData("4d64e5c7-75b5-4eeb-8721-5f14c7f2d631", "currentPass*1", "", 1)] // NewPassword empty
        [InlineData("00000000-0000-0000-0000-000000000000", "", "", 2)] // Passwords fields empty
        public void ValidateModel_ChangePassword_ReturnsErrorsNumber(Guid userId, string currentPassword, string newPassword, int expectedErrors)
        {
            var request = new ChangePasswordModel
            {
                UserId = userId,
                CurrentPassword = currentPassword,
                NewPassword = newPassword
            };

            var errorList = ValidateModel(request);

            Assert.Equal(expectedErrors, errorList.Count);
        }
    }
}