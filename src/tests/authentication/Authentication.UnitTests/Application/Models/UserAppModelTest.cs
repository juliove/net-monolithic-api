namespace Authentication.UnitTests.Application.Models
{
    using Authentication.Application.Models;

    public class UserAppModelTest : BaseTests
    {
        [Theory]
        [InlineData("test@Hexasystems.com", "TestUser", true, 0)] // All data is correct.
        [InlineData("", "TestUser", true, 1)] // Empty Email.
        [InlineData("invalid-email", "TestUser", true, 1)] // Wrong email format.
        [InlineData("test@Hexasystems.com", "", true, 1)] // UserName Empty
        [InlineData("test@Hexasystems.com", "TestUser", false, 1)] // Person Model empty.
        public void ValidateModel_CreateUserAppModel_ReturnsErrorsNumber(string email, string userName, bool hasPerson, int numberExpectedErrors)
        {
            var request = new UserAppModel
            {
                Id = Guid.NewGuid(),
                Email = email,
                UserName = userName,
                PersonModel = hasPerson
                    ? new PersonModel
                    {
                        Id = Guid.NewGuid(),
                        BiometricId = "123456789",
                        Name = "Hexa",
                        LastName = "Systems",
                        NickName = "Hexa80",
                        CreatedBy = email,
                        CreatedAt = DateTime.UtcNow
                    }
                    : null!
            };

            var errorList = ValidateModel(request);

            Assert.Equal(numberExpectedErrors, errorList.Count);
        }
    }
}
