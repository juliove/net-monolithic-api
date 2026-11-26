namespace Authentication.UnitTests.Application.Models
{
    using Authentication.Application.Models;

    public class RuleActionModelTest : BaseTests
    {
        [Theory]
        [InlineData( "D25F490C-13D8-4F5A-0BD8-08DC9D2FE373", "ECE476D1-704F-4DEA-7988-08DC9D2FE35B", "test@hexasystems.com", 0)] // All data is correct.
        [InlineData(null, "ECE476D1-704F-4DEA-7988-08DC9D2FE35B", "test@hexasystems.com", 1)] // RuleId is null.
        [InlineData( "D25F490C-13D8-4F5A-0BD8-08DC9D2FE373", null, "test@hexasystems.com", 1)] // ActionId is null.
        [InlineData(null, null, "test@hexasystems.com", 2)] // RuleId and ActionId are null.
        public void ValidateModel_CreateRuleAction_ReturnsErrorsNumber(string? ruleId, string? actionId, string? createdBy, int numberExpectedErrors)
        {
            var request = new RuleActionModel
            {
                Id = new Guid(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy,
                
                RuleId = ruleId != null ? new Guid(ruleId) : Guid.Empty,
                ActionId = actionId != null ? new Guid(actionId) : Guid.Empty,
            };

            var errorList = ValidateModel(request);

            Assert.Equal(numberExpectedErrors, errorList.Count);
        }
    }
}
