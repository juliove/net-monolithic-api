using System.ComponentModel.DataAnnotations;
using Core.Domain.IEntities;

namespace Core.Domain.Entities
{
    /// <summary>
    /// Auditable entity to use general.
    /// </summary>
    public class AuditableEntity : IAuditableEntity
    {
        #region Constructor

        public AuditableEntity() { }

        #endregion

        #region Properties

        /// <summary>
        /// Date on which object was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = default!;

        /// <summary>
        /// Creator user.
        /// </summary>
        [MaxLength(100)]
        public string CreatedBy { get; set; } = default!;

        /// <summary>
        /// Date on which object was updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// The user who makes the modification.
        /// </summary>
        [MaxLength(100)]
        public string? UpdatedBy { get; set; }

        #endregion
    }
}
