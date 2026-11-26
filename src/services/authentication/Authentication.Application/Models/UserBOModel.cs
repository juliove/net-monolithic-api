namespace Authentication.Application.Models
{
    using Core.Application.Models;
    using Core.Domain.Validation;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// User model to manage the user information.
    /// </summary>
    public class UserBOModel : BaseModel
    {
        #region Constructor

        public UserBOModel() { }

        #endregion

        #region Attributes

        /// <summary>
        /// Override Email from IdentityUser.
        /// </summary>
        [Required(ErrorMessage = "The Email is Required")]
        [RegularExpression(@"^[a-zA-Z0-9.+_-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,10}$", ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = default!;

        /// <summary>
        /// User password.
        /// </summary>
        public string? Password { get; set; }


        /// <summary>
        /// Active or Inactive.
        /// </summary>
        [DefaultValue(true)] 
        public bool IsActive { get; set; }

        /// <summary>
        /// User avatar
        /// </summary>
        public string? Avatar { get; set; }

        #endregion

        #region Relationship

        /// <summary>
        /// Role identifier.
        /// </summary>
        [NotEmptyGuid(ErrorMessage = "The Role is Required")] 
        public Guid RoleId { get; set; } = default!;

        /// <summary>
        /// Role name.
        /// </summary>
        public string? RoleName { get; set; }

        /// <summary>
        /// PersonModel information.
        /// </summary>
        [Required(ErrorMessage = "The Person is Required")]

        public virtual PersonModel PersonModel { get; set; } = default!;

        /// <summary>
        /// PersonModel information.
        /// </summary>
        //public RoleModel? RoleModel { get; set; } = null;

        #endregion
    }
}
