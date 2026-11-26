namespace Authentication.UnitTests.Application.Models
{
    using Authentication.Application.Models;

    public class PersonModelTest : BaseTests
    {
        [Theory]
        [InlineData("test@hexasystems.com", "19008482", "Julio", "Veliz", "Jules", 0)] // All data is correct.
        [InlineData("test@hexasystems.com", "19008482", "Julio", "Veliz",null, 0)] // NickName is null but it is not required.
        [InlineData("test@hexasystems.com", "19008482", "Julio", "Veliz", "J", 1)] // NickName is incorrect. The length is less than 2.
        [InlineData("test@hexasystems.com", "19008482", "J", "Veliz", "Jules", 1)] // Name is incorrect'. The length is less than 2.
        [InlineData("test@hexasystems.com", "19008482", "LastName has a number of characters greater than 20", "Veliz", "Jules", 1)] // Name is incorrect'. The length is greater than 20.
        [InlineData("test@hexasystems.com", "19008482", "Julio", "V", "Jules", 1)] // LastName is incorrect. The length is less than 2.
        [InlineData("test@hexasystems.com", "19008482", "Julio", "LastName has a number of characters greater than 20", "Jules", 1)] // LastName is incorrect'. The length is greater than 20.
        [InlineData("test@hexasystems.com", "19008482", "Julio", "Veliz", "LastName has a number of characters greater than 20", 1)] // NickName is incorrect'. The length is greater than 20.
        [InlineData("test@hexasystems.com", "19008482", "", "Veliz", "Jules", 1)] // Name is incorrect. It cannot be empty.
        [InlineData("test@hexasystems.com", "19008482", "", "", "Jules", 2)] // Name and LastName are incorrect. They cannot be empty.
        [InlineData("test@hexasystems.com", "19008482", null, null, null, 2)] // Name and LastName are incorrect. They cannot be null.
        [InlineData("test@hexasystems.com", "19008482", "", "", "", 3)] // Name, LastName and NickName are incorrect. They cannot be empty.
        public void ValidateModel_CreatePerson_ReturnsErrorsNumber(string? createdBy, string? biometricId, string? name, string? lastName, string? nickName, int numberExpectedErrors)
        {
            var request = new PersonModel
            {
                Id = new Guid(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy,
                BiometricId = biometricId,
                Name = name!,
                LastName = lastName!,
                NickName = nickName
            };

            var errorList = ValidateModel(request);

            Assert.Equal(numberExpectedErrors, errorList.Count);
        }
    }
}
