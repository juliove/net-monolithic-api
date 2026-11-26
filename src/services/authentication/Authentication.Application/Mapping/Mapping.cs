namespace Authentication.Application.Mapping
{
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using AutoMapper;

    /// <summary>
    /// User mapping.
    /// </summary>
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Action, ActionModel>()
             .ForMember(tgt => tgt.IconFamily, opt => opt.Ignore())
             .ReverseMap();

            CreateMap<Rule, RuleModel>()
                .ReverseMap();

            CreateMap<RuleAction, RuleActionModel>()
                .ReverseMap();

            CreateMap<Role, RoleModel>()
                .ForPath(tgt => tgt.RuleActions, opt => opt.MapFrom(src => src.RuleActions))
                .ReverseMap();

            CreateMap<Person, PersonModel>()
                .ReverseMap();

            CreateMap<UserBO, UserBOModel>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.PersonModel, opt => opt.MapFrom(src => src.Person))
                .ReverseMap();

            CreateMap<UserApp, UserAppModel>()
                .ForMember(dest => dest.PersonModel, opt => opt.MapFrom(src => src.Person))
                .ReverseMap();

            CreateMap<Setting, SettingModel>()
                .ForMember(dest => dest.GlobalProfitRate, opt => opt.Ignore())
                .ReverseMap();

        }
    }
}
