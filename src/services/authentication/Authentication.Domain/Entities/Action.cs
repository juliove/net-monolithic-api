namespace Authentication.Domain.Entities
{
    using Core.Domain.Entities;

    /// <summary>
    /// Action entity to events.
    /// </summary>
    public class Action : BaseEntity
    {
        #region Constructor

        public Action()
        {
        }

        #endregion

        #region Variables

        /// <summary>
        /// RuleActions list.
        /// </summary>
        public ICollection<RuleAction> RuleActions { get; set; } = new List<RuleAction>();

        /// <summary>
        /// Action Code.
        /// </summary>
        public string Code { get; set; } = default!;

        /// <summary>
        /// Action Name.
        /// </summary>
        public string Name { get; set; } = default!;

        #endregion
    }
}
