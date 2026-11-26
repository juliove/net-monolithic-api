namespace Authentication.Application.Models
{
    using Core.Application.Models;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Role model.
    /// </summary>
    public class RoleModel : BaseModel
    {
        #region Constructor

        public RoleModel()
        {
        
        }

        #endregion

        #region Attributes

        /// <summary>
        /// Status to role(Active/Inactive)
        /// </summary>  
        public bool IsActive { get; set; } = default!;

        /// <summary>
        /// Role name.
        /// </summary>
        [Required(ErrorMessage = "The Name is Required")] 
        public string Name { get; set; } = default!;

        /// <summary>
        /// Role name.
        /// </summary>
        [Required(ErrorMessage = "The Code is Required")]
        public string Code { get; set; } = default!;

        /// <summary>
        /// RuleActionRoles list
        /// </summary>
        public ICollection<RuleActionModel>? RuleActions { get; set; } = new List<RuleActionModel>();

        #endregion
    }
}
