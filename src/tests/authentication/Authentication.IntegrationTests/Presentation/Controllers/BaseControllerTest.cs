namespace Authentication.IntegrationTests.Presentation.Controllers
{
    using Authentication.Api;
    using Authentication.Application.Models;
    using Authentication.IntegrationTests.Presentation;
    using Authentication.IntegrationTests.Presentation.Data;
    using Newtonsoft.Json;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Base class for controller integration tests.
    /// 
    /// Architecture:
    /// - Implements IClassFixture for xUnit fixture injection
    /// - Implements IAsyncLifetime for proper async initialization and cleanup
    /// - Each test class gets its own CustomWebApplicationFactory instance
    /// - Each factory seeds the database independently (fresh data per test class)
    /// - Tests run sequentially within [Collection("Database collection")]
    /// - Full isolation prevents cross-test interference
    /// 
    /// Lifecycle:
    /// 1. BaseControllerTest.ctor() - Called by xUnit with factory injected
    /// 2. InitializeAsync() - Async setup (creates client, seeds DB, authenticates)
    /// 3. Test method runs - With fully initialized app
    /// 4. DisposeAsync() - Cleanup (disposes resources)
    /// 
    /// Performance:
    /// - Startup invocation: ~100-200ms per test class
    /// - Database seeding: ~50-100ms per test class
    /// - Total setup time: ~200-300ms per test class
    /// </summary>
    public class BaseControllerTest : IClassFixture<CustomWebApplicationFactory<Program>>, IAsyncLifetime
    {
        #region Properties

        /// <summary>
        /// The web application factory instance used to create the test web host.
        /// </summary>
        private readonly CustomWebApplicationFactory<Program> _factory;

        /// <summary>
        /// HTTP client configured with authentication for making API requests during tests.
        /// Initialized in InitializeAsync after seeding and authentication.
        /// </summary>
        public HttpClient _client = null!;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseControllerTest"/> class.
        /// </summary>
        /// <param name="factory">Web application factory for configuring the test host and seeding the database.</param>
        /// <exception cref="ArgumentNullException">Thrown if factory is null.</exception>
        public BaseControllerTest(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        #endregion

        #region IAsyncLifetime Implementation

        /// <summary>
        /// Asynchronous initialization called by xUnit before test execution.
        /// Sets up the HTTP client, seeds the database, and authenticates.
        /// </summary>
        public async Task InitializeAsync()
        {
            try
            {
                var newClient = _factory.CreateClient();

                _factory.SeedDatabase();

                await AddTokenToClientAsync(newClient);
                _client = newClient;
            }
            catch (Exception ex)
            {
                throw new Exception($"Initialization failed:: {ex.Message}");
            }
        }

        /// <summary>
        /// Asynchronous cleanup called by xUnit after test execution.
        /// Disposes resources and cleans up.
        /// </summary>
        public async Task DisposeAsync()
        {
            try
            {
                _client?.Dispose();

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                throw new Exception($"Cleanup failed: {ex.Message}");
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Initialize a new client with authentication token for user5.
        /// </summary>
        /// <returns>Completed task.</returns>
        /// <exception cref="Exception">Thrown if token retrieval fails.</exception>
        private async Task AddTokenToClientAsync(HttpClient client)
        {
            var sessionModel = new SessionModel
            {
                Email = "user5@Hexasystems.com",
                Password = "Password1234",
                RememberMe = true,
            };
            var stringContent = new StringContent(JsonConvert.SerializeObject(sessionModel), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/api/sessions/login", stringContent);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(responseContent);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenResponse!.Token);
            }
            else
            {
                throw new Exception("Failed to retrieve token");
            }
        }

        #endregion
    }
}