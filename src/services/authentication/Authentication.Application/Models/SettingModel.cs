namespace Authentication.Application.Models
{
    using Core.Application.Models;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Setting model.
    /// </summary>
    public class SettingModel : BaseModel
    {
        #region Constructor

        public SettingModel() { }

        #endregion

        #region Attributes

        /// <summary>
        /// Address of email server.
        /// </summary>
        [Required(ErrorMessage = "Address of email server is required.")]
        public string AddressEmailServer { get; set; } = default!;

        /// <summary>
        /// Password of email server.
        /// </summary>
        [Required(ErrorMessage = "Password of email server is required.")]
        public string PasswordEmailServer { get; set; } = default!;

        /// <summary>
        /// Host of email server.
        /// </summary>
        [Required(ErrorMessage = "Host of email server is required.")]
        public string HostEmailServer { get; set; } = default!;

        /// <summary>
        /// Port of email server.
        /// </summary>
        [Required(ErrorMessage = "Port of email server is required.")]
        public int PortEmailServer { get; set; } = default!;

        /// <summary>
        /// Profit Rate to yhe utility.
        /// </summary>
        [Required(ErrorMessage = "Profit rate is required.")]
        public int GlobalProfitRate { get; set; } = default!;

        #endregion
    }
}
