namespace Authentication.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    public class ResetPasswordModel
    {
        public ResetPasswordModel()
        { }

        /// <summary>
        /// User identifier.
        /// </summary>
        [Required(ErrorMessage = "UserId is required")]
        [DefaultValue("00000000-0000-0000-0000-000000000000")]
        public Guid UserId { get; set; } = default!;

        /// <summary>
        /// User token.
        /// </summary>
        [Required(ErrorMessage = "Token is required")]
        public string Token { get; set; } = default!;

        /// <summary>
        /// New password to reset.
        /// </summary>
        [Required(ErrorMessage = "New Password is required")]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[0-9])(?=.*?[^\w\s]).{8,}$", ErrorMessage = "the Password must contains at least one caps, one number, one special character, and must have as least 8 chars length")]
        public string NewPassword { get; set; } = default!;

        /// <summary>
        /// User email to reset password.
        /// </summary>
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = default!;

        /// <summary>
        /// Indicates if the user comes from the Back Office web.
        /// </summary>
        public bool IsUserBO { get; set; }
    }
}
