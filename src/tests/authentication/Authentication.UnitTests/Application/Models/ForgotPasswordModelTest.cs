namespace Authentication.UnitTests.Application.Models
{
    using Authentication.Application.Models;

    public class ForgotPasswordModelTest : BaseTests
    {
        [Theory]
        [InlineData("test@Hexasystems.com", 0)] //  All data correct (0 errors)
        [InlineData("", 1)]  //  Empty Email (1 error )

        public void ValidateModel_ForgotPassword_ReturnsErrorsNumber(string email, int expectedErrors)
        {
            var request = new ForgotPasswordModel
            {

                Email = email,

            };

            var errorList = ValidateModel(request);

            Assert.Equal(expectedErrors, errorList.Count);
        }
    }
}
