namespace Authentication.Application.Models
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Forgot password model.
    /// </summary>
    public class ForgotPasswordModel
    {
        #region Constructor

        public ForgotPasswordModel()
        { }

        #endregion

        #region Attributes

        /// <summary>
        /// User email.
        /// </summary>
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; } = default!;

        #endregion
    }
}
