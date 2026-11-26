namespace Authentication.Application.Models
{
    using Core.Application.Models;

    /// <summary>
    /// Rule Model.
    /// </summary>
    public class RuleModel : BaseModel
    {
        #region Constructor

        public RuleModel()
        {
        }

        #endregion

        #region Attributes

        /// <summary>
        /// Authorization Rule Code.
        /// </summary>
        public string Code { get; set; } = default!;

        /// <summary>
        /// Authorization Rule Name.
        /// </summary>
        public string Name { get; set; } = default!;

        /// <summary>
        /// Authorization Rule Path.
        /// </summary>
        public string Url { get; set; } = default!;

        /// <summary>
        /// Authorization Rule Module.
        /// </summary>
        public string Module { get; set; } = default!;

        /// <summary>
        /// Authorization Rule Parent.
        /// </summary>
        public string? Parent { get; set; }

        /// <summary>
        /// Rule Level.
        /// </summary>
        public int Level { get; set; } = 0!;

        /// <summary>
        /// Rule Order.
        /// </summary>
        public int Order { get; set; } = 0!;

        /// <summary>
        /// Rule Icon.
        /// </summary>
        public string? Icon { get; set; }

        #endregion
    }
}
