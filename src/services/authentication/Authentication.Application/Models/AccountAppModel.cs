namespace Authentication.Application.Models
{
    using System.ComponentModel.DataAnnotations;

    public class AccountAppModel
    {

        #region Constructor

        public AccountAppModel() { }

        #endregion

        #region Attributes

        //// <summary>
        /// User name.
        /// </summary>
        [Required(ErrorMessage = "The UserName is Required.")]
        public string UserName { get; set; } = default!;

        /// <summary>
        /// User email.
        /// </summary>
        [Required(ErrorMessage = "The Email is Required.")]
        [RegularExpression(@"^[a-zA-Z0-9.+_-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,10}$", ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = default!;

        /// <summary>
        /// Generated token.
        /// </summary>
        [Required(ErrorMessage = "The Token is Required.")]

        public string Token { get; set; } = default!;


        /// <summary>
        /// Attribute to remember the loging datas.
        /// </summary>
        public bool RememberMe { get; set; }

        /// <summary>
        /// Expiration time.
        /// </summary>
        [Required(ErrorMessage = "The Expiration time is Required.")]

        public string Expiration { get; set; } = default!;




        /// <summary>
        /// Expiration time in milliseconds.
        /// </summary>
        [Range(0, double.MaxValue, ErrorMessage = "The ExpirationMS must be a positive number.")]

        public double ExpirationMS { get; set; }

        /// <summary>
        /// User Account owner
        /// </summary>
        [Required(ErrorMessage = "The User is required.")]

        public UserAppModel User { get; set; } = default!;

        /// <summary>
        /// Last platform of login.
        /// </summary>
        public string? LastLoginOS { get; set; }

        /// <summary>
        /// Hash to validate user token
        /// </summary>
        public string? RefreshToken { get; set; }

        #endregion
    }
}
