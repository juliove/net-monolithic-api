using Core.Application.Models;

namespace Authentication.Application.Models
{
    /// <summary>
    /// Actions model.
    /// </summary>
    public class ActionModel : BaseModel
    {
        #region Constructor

        public ActionModel()
        {
        }

        #endregion

        #region Variables

        /// <summary>
        /// Actions Code.
        /// </summary>
        public string Code { get; set; } = default!;

        /// <summary>
        /// Actions Name.
        /// </summary>
        public string Name { get; set; } = default!;

        /// <summary>
        /// Actions Icon
        /// </summary>
        public string? IconFamily { get; set; }

        #endregion
    }
}
