namespace Authentication.Api
{
    using Authentication.Api.Services;
    using Core.Application.Swagger;
    using Core.Infrastructure.Authorization.Extensions;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.HttpOverrides;
    using Microsoft.IdentityModel.Tokens;
    using System.Text;
    using System.Text.Json.Serialization;
    using Microsoft.OpenApi;
    using Core.Infrastructure.Authorization;
    using Core.Infrastructure.Authorization.Resolvers;

    /// <summary>
    /// Handled dependency injection from the presentation layer.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Configuration to the presentation layer.
        /// </summary>
        /// <param name="services">Configuration service provider.</param>
        /// <param name="configuration">Configuration environment.</param>
        /// <returns></returns>
        public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
        {
            #region Controllers

            services.AddControllers()
                    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
            
            services.AddEndpointsApiExplorer();

            #endregion

            #region Authentication

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Tokens_Key"] ?? "")),
                    ValidateIssuer = true,
                    ValidIssuer = configuration["Tokens_Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["Tokens_Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    RequireExpirationTime = true,
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers["Token-Expired"] = "true";
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            #endregion

            #region Cors

            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                    builder => builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
            });

            #endregion

            #region Swagger

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "myapinet - Authentication API (Net 10) ",
                    Version = "v1",
                    Description = "This API is designed for the management of users, accounts and configuration of both the Back Office system and the mobile application.",
                    TermsOfService = null
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter into field the word 'Bearer' followed by a space and the JWT value",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                options.AddSecurityRequirement(openApiDocument =>
                    new OpenApiSecurityRequirement
                    {
                        { new OpenApiSecuritySchemeReference("Bearer", openApiDocument, null), new List<string>() }
                    });

                //var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                //var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                //options.IncludeXmlComments(xmlPath);

                //Register operation filter
                options.OperationFilter<AuthOperationFilter>();
            });

            #endregion

            #region Insights

            // The following line enables Application Insights telemetry collection.
            services.AddApplicationInsightsTelemetry();

            #endregion

            #region Authorization

            services.AddHttpContextAccessor();
            services.AddScoped<IUserContext, UserContext>();
            services.AddKairosAuthorization();
            services.AddScoped<IResourceOwnerResolver, Core.Infrastructure.Authorization.Resolvers.UserAppOwnerResolver>();

            services.AddAuthorization(options =>
            {
                options.AddPolicy("BackOfficeOnly", policy => policy.RequireClaim("user_type", "BO"));
                options.AddPolicy("AppUserOnly", policy => policy.RequireClaim("user_type", "APP"));
            });

            #endregion

            #region Seed

            services.AddHostedService<AuthenticationSeedHostedService>();

            #endregion

            #region HTTPS

            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            });

            #endregion

            return services;
        }
    }
}

