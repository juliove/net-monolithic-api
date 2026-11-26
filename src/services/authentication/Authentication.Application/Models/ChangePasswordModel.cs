namespace Authentication.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Change password model.
    /// </summary>
    public class ChangePasswordModel
    {
        #region Constructor

        public ChangePasswordModel()
        { }

        #endregion

        #region Attributes

        /// <summary>
        /// User identifier.
        /// </summary>
        [Required(ErrorMessage = "UserId is required")]
        [DefaultValue("00000000-0000-0000-0000-000000000000")]
        public Guid UserId { get; set; } = default!;

        /// <summary>
        /// Current password.
        /// </summary>
        [Required(ErrorMessage = "Current password is required")]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[0-9])(?=.*?[^\w\s]).{8,}$")]
        public string CurrentPassword { get; set; } = default!;

        /// <summary>
        /// New password.
        /// </summary>
        [Required(ErrorMessage = "New Password is required")]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[0-9])(?=.*?[^\w\s]).{8,}$")]
        public string NewPassword { get; set; } = default!;

        #endregion
    }
}
