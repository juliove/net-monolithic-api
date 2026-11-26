

namespace Authentication.UnitTests.Application.Models
{
    using System.ComponentModel.DataAnnotations;
    using Authentication.Application.Models;

    public class UserBOTest : BaseTests
    {
        [Theory]
        [InlineData("test@Hexasystems.com", "11111111-1111-1111-1111-111111111111", true, 0)] // All data is correct
        [InlineData("", "11111111-1111-1111-1111-111111111111", true, 1)] // Empty Email
        [InlineData("invalid-email", "11111111-1111-1111-1111-111111111111", true, 1)] // Wrong Email format
        [InlineData("test@Hexasystems.com", null, true, 1)] // RoleId empty
        [InlineData("test@Hexasystems.com", "11111111-1111-1111-1111-111111111111", false, 1)] // PersonModel Empty
        public void ValidateModel_CreateUserBO_ReturnsErrorsNumber(string? email, string? roleId, bool hasPerson, int numberExpectedErrors)
        {

            var request = new UserBOModel
            {
                Id = Guid.NewGuid(),
                Email = email!,
                IsActive = true,
                RoleId = roleId != null ? new Guid(roleId) : Guid.Empty,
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
