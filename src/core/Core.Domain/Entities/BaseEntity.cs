namespace Core.Domain.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Base entity to use general.
    /// </summary>
    public class BaseEntity : AuditableEntity
    {
        #region Constructor

        public BaseEntity() { }

        #endregion

        #region Properties

        /// <summary>
        /// Primary key to entities
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        #endregion
    }
}
