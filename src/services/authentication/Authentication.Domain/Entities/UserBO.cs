namespace Authentication.Domain.Entities
{
    using Microsoft.AspNetCore.Identity;
    using System;
    using Core.Domain.IEntities;

    /// <summary>
    /// User entity.
    /// </summary>
    public class UserBO : IdentityUser<Guid>, IAuditableEntity
    {
        #region Constructor

        public UserBO() { }

        #endregion

        #region Attributes

        /// <summary>
        /// Override UserName from IdentityUser.
        /// </summary>
        public override string? UserName { get; set; } = default;

        /// <summary>
        /// Override Email from IdentityUser.
        /// </summary>
        public override string? Email { get; set; } = default;

        /// <summary>
        /// Override PasswordHash from IdentityUser.
        /// </summary>
        public override string? PasswordHash { get; set; } = default;

        /// <summary>
        /// Active or Inactive.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// User avatar
        /// </summary>
        public string? Avatar { get; set; }

        /// <summary>
        /// Creation date to the record.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow!;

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
        /// Hash to validate user token
        /// </summary>
        public string? RefreshToken { get; set; }

        #endregion

        #region Relationship

        /// <summary>
        /// Role identifier.
        /// </summary>
        public Guid RoleId { get; set; } = default!;

        /// <summary>
        /// Role information.
        /// </summary>
        public Role? Role { get; set; }

        /// <summary>
        /// Person identifier.
        /// </summary>
        public Guid PersonId { get; set; } = default!;

        /// <summary>
        /// Person information.
        /// </summary>
        public Person Person { get; set; } = default!;

        #endregion
    }
}
