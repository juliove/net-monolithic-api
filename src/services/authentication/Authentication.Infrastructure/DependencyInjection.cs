namespace Authentication.Infrastructure
{
    using System.Reflection;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using Authentication.Infrastructure.Authorization;
    using Authentication.Infrastructure.Repositories;
    using Core.Infrastructure.Authorization.Extensions;
    using DataContext;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Class to configure the Infrastructure services.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,
            IConfiguration configuration, bool isTest = false)
        {
            services.AddPersistence(configuration, isTest);
            services.AddKairosAuthorization();
            return services;
        }

        private static IServiceCollection AddPersistence(this IServiceCollection services,
            IConfiguration configuration, bool isTest = false)
        {
            #region Context

            if (isTest)
            {
                services.AddDbContext<ContextDB>(options =>
                               options.UseInMemoryDatabase("TestDatabase")
                               .UseLazyLoadingProxies(false));
            }
            else
            {
                services.AddDbContext<ContextDB>(options =>
                {
                    options.UseSqlServer(configuration["ConnectionStrings:SQLServer"],
                                            sqlServerOptionsAction: sqlOptions =>
                                            {
                                                sqlOptions.MigrationsAssembly(typeof(ContextDB).GetTypeInfo().Assembly.FullName);
                                                sqlOptions.EnableRetryOnFailure(maxRetryCount: 10, maxRetryDelay: TimeSpan.FromSeconds(30), errorNumbersToAdd: null); //Enable retry on failure case
                                            });
                });
            }

            #endregion

            #region Identity

            //Identity to back office users.
            services.AddIdentity<UserBO, Role>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ContextDB>()
            .AddDefaultTokenProviders();

            //Identity to mobile users.
            services.AddIdentityCore<UserApp>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ContextDB>()
            .AddDefaultTokenProviders();

            #endregion

            #region Repositories

            services.AddScoped<IPersonRepository, PersonRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserAppRepository, UserAppRepository>();
            services.AddScoped<IUserClaimAppRepository, UserClaimAppRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IRuleRepository, RuleRepository>();
            services.AddScoped<IActionRepository, ActionRepository>();
            services.AddScoped<IRuleActionRepository, RuleActionRepository>();
            services.AddScoped<ISettingRepository, SettingRepository>();

            #endregion

            #region Authorization Resolvers

            services.AddScoped<Core.Infrastructure.Authorization.Resolvers.IResourceOwnerResolver, UserAppOwnerResolver>();

            #endregion

            return services;
        }
    }
}
