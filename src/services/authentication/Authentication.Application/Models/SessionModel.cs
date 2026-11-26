namespace Authentication.Application.Models
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Session model.
    /// </summary>
    public class SessionModel
    {
        #region Constructor

        public SessionModel() 
        { }

        #endregion

        #region Attributes

        /// <summary>
        /// User email.
        /// </summary>
        /// 
        [Required(ErrorMessage = "Email is required.")]
        [RegularExpression(@"^[a-zA-Z0-9.+_-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,10}$", ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = default!;

        /// <summary>
        /// Password user.
        /// </summary>
        [Required(ErrorMessage = "Password is requerid.")]
        public string Password { get; set; } = default!;

        /// <summary>
        /// Indicates whether the user's credentials will be remembered.
        /// </summary>
        public bool RememberMe { get; set; }

        #endregion
    }
}
