namespace Authentication.Domain.Entities
{
    using Microsoft.AspNetCore.Identity;
    using Core.Domain.IEntities;

    /// <summary>
    /// Role entity
    /// </summary>
    public class Role : IdentityRole<Guid>, IAuditableEntity
    {
        #region Constructor

        public Role()
        {
        }

        #endregion

        #region Attributes

        /// <summary>
        /// Creation date to the record.
        /// </summary>
        public DateTime CreatedAt { get; set; } = default!;

        /// <summary>
        /// User creator of the record.
        /// </summary>
        public string CreatedBy { get; set; } = default!;

        /// <summary>
        /// Update date to the record.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User that modify the record.
        /// </summary>
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// Status to role(Active/Inactive)
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Override UserName from IdentityUser.
        /// </summary>
        public override string? Name { get; set; } = default;

        /// <summary>
        /// Code of the record.
        /// </summary>
        public string Code { get; set; } = default!;

        #endregion

        #region Relationships

        /// <summary>
        /// User list that have this role.
        /// </summary>
        public IList<UserBO>? Users { get; set; }

        /// <summary>
        /// Rule Actions list that have this role.
        /// </summary>
        public IList<RuleAction> RuleActions { get; set; } = new List<RuleAction>();

        #endregion
    }
}
