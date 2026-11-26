namespace Core.Application.Models
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Base model for models.
    /// </summary>
    public class BaseModel : AuditableModel
    {
        #region Constructor

        public BaseModel() { }

        #endregion

        #region Properties

        /// <summary>
        /// Primary key to entities
        /// </summary>
        [Required(ErrorMessage = "The Id is Required")]
        [DefaultValue("00000000-0000-0000-0000-000000000000")]
        public Guid Id { get; set; }

        #endregion
    }
}
