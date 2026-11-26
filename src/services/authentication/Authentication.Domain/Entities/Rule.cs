namespace Authentication.Domain.Entities
{
    using Core.Domain.Entities;

    /// <summary>
    /// Rule entity to modules.
    /// </summary>
    public class Rule : BaseEntity
    {
        #region Constructor

        public Rule()
        {

        }

        #endregion

        #region Variables

        /// <summary>
        /// RuleActions list.
        /// </summary>
        public ICollection<RuleAction> RuleActions { get; set; } = new List<RuleAction>();

        /// <summary>
        /// Rule Code.
        /// </summary>
        public string Code { get; set; } = default!;

        /// <summary>
        /// Rule Name.
        /// </summary>
        public string Name { get; set; } = default!;

        /// <summary>
        /// Rule Path.
        /// </summary>
        public string Url { get; set; } = default!;

        /// <summary>
        /// Rule Module.
        /// </summary>
        public string Module { get; set; } = default!;

        /// <summary>
        /// Rule Parent.
        /// </summary>
        public string? Parent { get; set; }

        /// <summary>
        /// Rule Level.
        /// </summary>
        public int Level { get; set; } = 0!;

        /// <summary>
        /// Menu order.
        /// </summary>
        public int Order { get; set; } = 0!;

        /// <summary>
        /// Rule Icon.
        /// </summary>
        public string? Icon { get; set; }

        #endregion
    }
}
