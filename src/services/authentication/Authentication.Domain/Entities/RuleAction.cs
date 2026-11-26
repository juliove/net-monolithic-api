namespace Authentication.Domain.Entities
{
    using Core.Domain.Entities;

    /// <summary>
    /// RuleAction entity.
    /// </summary>
    public class RuleAction : BaseEntity
    {

        #region Constructor

        public RuleAction()
        {
        }

        #endregion

        #region Attributes

        /// <summary>
        /// Rule entity.
        /// </summary>
        public Rule Rule { get; set; } = default!;

        /// <summary>
        /// Rule Id.
        /// </summary>
        public Guid RuleId { get; set; } = default!;

        /// <summary>
        /// Action entity
        /// </summary>
        public Action Action { get; set; } = default!;

        /// <summary>
        /// Action.
        /// </summary>
        public Guid ActionId { get; set; } = default!;

        /// <summary>
        /// Role
        /// </summary>
        public Role? Role { get; set; }

        /// <summary>
        /// Role Id.
        /// </summary>
        public Guid RoleId { get; set; } = default!;

        #endregion
    }
}
