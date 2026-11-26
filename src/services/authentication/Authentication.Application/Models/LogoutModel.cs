namespace Authentication.Application.Models
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Logout model.
    /// </summary>
    public class LogoutModel
    {
        #region Constructor

        public LogoutModel()
        { }

        #endregion

        #region Attributes

        /// <summary>
        /// User email.
        /// </summary>
        [Required(ErrorMessage = "Email is requerid")]
        public Guid UserId { get; set; } = default!;

        /// <summary>
        /// Indicates if the user comes from the mobile app.
        /// </summary>
        public bool IsUserBO { get; set; }

        #endregion
    }
}
