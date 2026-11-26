namespace Authentication.Application.Models
{
    using Authentication.Domain.Enums;
    using Core.Application.Models;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// User model to manage the mobile users information.
    /// </summary>
    public class UserAppModel : BaseModel
    {
        #region Constructor

        public UserAppModel() { }

        #endregion

        #region Attributes

        /// <summary>
        /// Override Email from IdentityUser.
        /// </summary>
        [Required(ErrorMessage = "The Email is Required.")]
        [RegularExpression(@"^[a-zA-Z0-9.+_-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,10}$", ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = default!;

        /// <summary>
        /// User Name.
        /// </summary>
        [Required(ErrorMessage = "The UserName is Required.")]
        public string UserName { get; set; } = default!;

        /// <summary>
        /// User verification
        /// </summary>
        [DefaultValue(false)]
        public bool IsVerified { get; set; }

        /// <summary>
        /// Phone1
        /// </summary>
        public string? Phone1 { get; set; }

        /// <summary>
        /// Phone2
        /// </summary>
        public string? Phone2 { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public bool? Status { get; set; }

        /// <summary>
        /// UserType
        /// </summary>
        public UserTypeEnum UserType { get; set; }

        #endregion

        #region Relationship

        /// <summary>
        /// PersonModel information.
        /// </summary>
        [Required(ErrorMessage = "The Person is Required")]
        public virtual PersonModel PersonModel { get; set; } = default!;


        #endregion
    }
}
