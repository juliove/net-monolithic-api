namespace Authentication.Api
{
    using Authentication.Application;
    using Authentication.Infrastructure;
    using Authentication.Api.Extensions;
    using Core.Application;
    using DataContext;


    /// <summary>
    /// Class to configure the application.
    /// </summary>
    public class Startup
    {
        #region variables

        /// <summary>
        /// Gets the application configuration.
        /// </summary>
        public IConfiguration _configuration { get; }
        private bool _isTest;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="Startup"/> class.
        /// </summary>
        /// <param name="configuration">The application configuration.</param>
        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
            _isTest = bool.Parse(_configuration["IsTest"] ?? "false");
        }

        #endregion

        #region Configure

        /// <summary>
        /// This method gets called by the runtime. Use this method to add services to the container.
        /// </summary>
        /// <param name="services">Configuration service provider.</param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddInfrastructure(_configuration, _isTest)
                    .AddApplication()
                    .AddPresentation(_configuration);
        }

        /// <summary>
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        /// </summary>
        /// <param name="app">Application builder</param>
        /// <param name="env">Current environment.</param>
        /// <param name="context">Database context.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ContextDB context)
        {
            #region Configuration

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseCors("CorsPolicy");

            app.UseSwagger()
                .UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint($"/swagger/v1/swagger.json", "Authentication API v1.0");
                    c.RoutePrefix = "swagger";
                });

            app.UseAuthentication();

            app.UseForwardedHeaders();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                if (_isTest == false)
                    app.ApplyMigrations();
            }
            else
            {
                app.UseHsts();
            }

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            #endregion
        }

        #endregion
    }
}
