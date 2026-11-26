namespace Authentication.Application.Models
{
    using Core.Application.Models;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// PersonModel model to manage the person information.
    /// </summary>
    public class PersonModel : BaseModel
    {
        #region Constructor

        public PersonModel()
        {
        }

        #endregion

        #region Variables

        /// <summary>
        /// Person BiometricID.
        /// </summary>
        public string? BiometricId { get; set; }
        
        /// <summary>
        /// PersonModel Name.
        /// </summary>
        [Required(ErrorMessage = "The Name is Required")]
        [StringLength(20, MinimumLength = 2)]
        public string Name { get; set; } = default!;
        
        /// <summary>
        ///  PersonModel LastName.
        /// </summary>
        [Required(ErrorMessage = "The LastName is Required")]
        [StringLength(20, MinimumLength = 2)]
        public string LastName { get; set; } = default!;
        
        /// <summary>
        ///  PersonModel NickName.
        /// </summary>
        [StringLength(20, MinimumLength = 2)]
        public string? NickName { get; set; }
        
        /// <summary>
        ///  PersonModel BirthDate.
        /// </summary>
        public DateTime? BirthDate { get; set; }
        
        /// <summary>
        ///  Qualification.
        /// </summary>
        public int? Qualification { get; set; }

        #endregion
    }
}
