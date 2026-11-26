namespace Authentication.Application.Models
{
    using System.ComponentModel.DataAnnotations;

    public class AccountModel
    {

        #region Constructor

        public AccountModel() { }

        #endregion

        #region Attributes

        //// <summary>
        /// User name.
        /// </summary>
        [Required(ErrorMessage = "The UserName is required.")]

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
        [Required(ErrorMessage = "The Token is required.")]

        public string Token { get; set; } = default!;

        /// <summary>
        /// Attribute to remember the loging datas.
        /// </summary>
        public bool RememberMe { get; set; }

        /// <summary>
        /// Expiration time.
        /// </summary>
        [Required(ErrorMessage = "The Expiration date is required.")]

        public string Expiration { get; set; } = default!;

        /// <summary>
        /// Expiration time in milliseconds.
        /// </summary>
        [Range(1, double.MaxValue, ErrorMessage = "ExpirationMS must be greater than zero.")]

        public double ExpirationMS { get; set; }

        /// <summary>
        /// User Account owner
        /// </summary>
        [Required(ErrorMessage = "The User is required.")]

        public UserBOModel User { get; set; } = default!;

        /// <summary>
        /// Permissions of user.
        /// </summary>
        [Required(ErrorMessage = "At least one Permission is required.")]

        public List<PermissionsModel> Permissions { get; set; } = default!;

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
