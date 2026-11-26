namespace Authentication.IntegrationTests.Presentation.Data
{
    using Newtonsoft.Json;

    /// <summary>
    /// Token response model for deserializing login API responses.
    /// </summary>
    public class TokenResponse
    {
        /// <summary>
        /// Gets or sets the JWT token string.
        /// </summary>
        [JsonProperty("token")]
        public string Token { get; set; } = null!;
    }
}
