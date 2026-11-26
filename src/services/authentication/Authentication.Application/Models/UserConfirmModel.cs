namespace Authentication.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class UserConfirmModel
    {
        public UserConfirmModel()
        { }

        /// <summary>
        /// User identifier.
        /// </summary>
        [Required(ErrorMessage = "UserId is required")]
        public Guid UserId { get; set; } = default!;

        /// <summary>
        /// User token
        /// </summary>
        [Required(ErrorMessage = "Token is required")]
        public string Token { get; set; } = default!;

        /// <summary>
        /// Indicates if the user comes from the Back Office web.
        /// </summary>
        public bool IsUserBO { get; set; }
    }
}
