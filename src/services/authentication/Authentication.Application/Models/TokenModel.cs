namespace Authentication.Application.Models
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Model to token information.
    /// </summary>
    public class TokenModel
    {
        #region Constructor

        public TokenModel() { }

        #endregion

        #region Attributes

        /// <summary>
        /// Access token.
        /// </summary>
        [Required(ErrorMessage = "AccessToken is required")] 
        public string AccessToken { get; set; } = default!;

        /// <summary>
        /// Hash to validate user.
        /// </summary>
        public string RefreshToken { get; set; } = default!;

        /// <summary>
        /// Expiration time.
        /// </summary>
        [Display(Name = "Expiration time")]
        public string Expiration { get; set; } = default!;

        #endregion
    }
}
