namespace Authentication.UnitTests.Application.Models
{
    using Authentication.Application.Models;

    public class RoleModelTest : BaseTests
    {
        [Theory]
        [InlineData("Role", "ROLE", "test@hexasystems.com",true, 0)] // All data is correct.
        [InlineData(null, "ROLE", "test@hexasystems.com", true, 1)] // name is null.
        [InlineData(null, null, "test@hexasystems.com", true, 2)] // name and role are null.
        public void ValidateModel_CreateRole_ReturnsErrorsNumber(string? name, string? code, string? createdBy, bool isActive, int numberExpectedErrors)
        {
            var request = new RoleModel
            {
                Id = new Guid(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy,
                Name = name!,
                Code = code!,
                IsActive = isActive
            };

            var errorList = ValidateModel(request);

            Assert.Equal(numberExpectedErrors, errorList.Count);
        }
    }
}
