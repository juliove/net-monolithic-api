namespace Authentication.Domain.Entities
{
    using Core.Domain.Entities;

    /// <summary>
    /// Setting entity to global variables.
    /// </summary>
    public class Setting : BaseEntity
    {
        #region Constructor

        public Setting() { }

        #endregion

        #region Attributes

        /// <summary>
        /// Address of email server.
        /// </summary>
        public string AddressEmailServer { get; set; } = default!;

        /// <summary>
        /// Password of email server.
        /// </summary>
        public string PasswordEmailServer { get; set; } = default!;

        /// <summary>
        /// Host of email server.
        /// </summary>
        public string HostEmailServer { get; set; } = default!;

        /// <summary>
        /// Port of email server.
        /// </summary>
        public int PortEmailServer { get; set; } = default!;


        #endregion
    }
}
