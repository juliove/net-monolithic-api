namespace Authentication.Application
{
    using Authentication.Application.IServices;
    using Authentication.Application.Service;
    using Authentication.Domain.Entities;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Application services dependency injection.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            #region Identity services

            services.AddScoped<SignInManager<UserBO>, SignInManager<UserBO>>();
            services.AddScoped<UserManager<UserBO>, UserManager<UserBO>>();
            services.AddScoped<SignInManager<UserApp>, SignInManager<UserApp>>();
            services.AddScoped<UserManager<UserApp>, UserManager<UserApp>>();

            #endregion

            #region Application services

            services.AddScoped<IPersonService, PersonService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IUserAppService, UserAppService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IAccountAppService, AccountAppService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IRuleService, RuleService>();
            services.AddScoped<IActionService, ActionService>();
            services.AddScoped<IRuleActionService, RuleActionService>();
            services.AddScoped<ISettingService, SettingService>();

            #endregion

            #region Mapper service

            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(Mapping.Mapping).Assembly));

            #endregion

            return services;
        }
    }
}
