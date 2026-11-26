namespace Authentication.Application.Models
{
    using Core.Application.Models;
    using Core.Domain.Validation;
    using System.ComponentModel;

    /// <summary>
    /// RuleAction model.
    /// </summary>
    public class RuleActionModel : BaseModel
    {
        #region Constructor

        public RuleActionModel()
        {
        }

        #endregion

        #region Attributes
        /// <summary>
        /// Role Id.
        /// </summary>
        [DefaultValue("00000000-0000-0000-0000-000000000000")]
        public Guid RoleId { get; set; }

        /// <summary>
        /// Role Id.
        /// </summary>
        [NotEmptyGuid(ErrorMessage = "The field can't be empty.")]
        public Guid RuleId { get; set; } = default!;

        /// <summary>
        /// Role Id.
        /// </summary>
        [NotEmptyGuid(ErrorMessage = "The field can't be empty.")]
        public Guid ActionId { get; set; } = default!;

        /// <summary>
        /// Rule entity.
        /// </summary>
        public RuleModel? Rule { get; set; }


        /// <summary>
        /// Actions entity
        /// </summary>
        public ActionModel? Action { get; set; }

        #endregion
    }
}
