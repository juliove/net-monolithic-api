namespace Authentication.UnitTests.Application.Mapping
{
    using Authentication.Application.Mapping;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using AutoMapper;
    using Microsoft.Extensions.Logging.Abstractions;
    using System.Runtime.CompilerServices;

    public class MappingTests
    {
        private readonly IConfigurationProvider _configuration;
        private readonly IMapper _mapper;

        public MappingTests()
        {
            _configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<Mapping>();
            }, NullLoggerFactory.Instance);

            _mapper = _configuration.CreateMapper();
        }

        [Fact]
        public void ShouldBeValidMapperConfiguration()
        {
            _configuration.AssertConfigurationIsValid();
        }

        [Theory]
        [InlineData(typeof(PersonModel), typeof(Person))]
        [InlineData(typeof(Person), typeof(PersonModel))]
        [InlineData(typeof(UserBOModel), typeof(UserBO))]
        [InlineData(typeof(UserBO), typeof(UserBOModel))]
        [InlineData(typeof(UserAppModel), typeof(UserApp))]
        [InlineData(typeof(UserApp), typeof(UserAppModel))]
        [InlineData(typeof(ActionModel), typeof(Action))]
        [InlineData(typeof(Action), typeof(ActionModel))]
        [InlineData(typeof(RuleModel), typeof(Rule))]
        [InlineData(typeof(Rule), typeof(RuleModel))]
        [InlineData(typeof(RuleActionModel), typeof(RuleAction))]
        [InlineData(typeof(RuleAction), typeof(RuleActionModel))]
        [InlineData(typeof(RoleModel), typeof(Role))]
        [InlineData(typeof(Role), typeof(RoleModel))]
        [InlineData(typeof(Setting), typeof(SettingModel))]

        public void Map_SourceToDestination_ExistConfiguration(Type origin, Type destination)
        {
            var instance = RuntimeHelpers.GetUninitializedObject(origin);

            _mapper.Map(instance, origin, destination);
        }
    }
}
