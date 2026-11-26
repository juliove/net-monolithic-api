namespace Core.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Auditable model base.
    /// </summary>
    public class AuditableModel
    {
        #region Constructor

        public AuditableModel()
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Date on which object was created.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Creator user.
        /// </summary>
        public string? CreatedBy { get; set; } = default!;

        /// <summary>
        /// Date on which object was created.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// The user who makes the modification.
        /// </summary>
        public string? UpdatedBy { get; set; }

        #endregion
    }
}
