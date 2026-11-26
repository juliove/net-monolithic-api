namespace Core.Domain.IEntities
{
    using System;

    /// <summary>
    /// Defines the audit properties for entities that need creation and modification tracking.
    /// Allows the DbContext AuditEntities() method to automatically populate these fields
    /// from the JWT token on save, regardless of the entity's inheritance chain.
    /// </summary>
    public interface IAuditableEntity
    {
        /// <summary>
        /// Date on which the entity was created.
        /// </summary>
        DateTime CreatedAt { get; set; }

        /// <summary>
        /// User who created the entity.
        /// </summary>
        string CreatedBy { get; set; }

        /// <summary>
        /// Date on which the entity was last updated.
        /// </summary>
        DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User who last updated the entity.
        /// </summary>
        string? UpdatedBy { get; set; }
    }
}
