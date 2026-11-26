namespace Authentication.Domain.Entities
{
    using Authentication.Domain.Enums;
    using Microsoft.AspNetCore.Identity;
    using Core.Domain.IEntities;

    public class UserApp : IdentityUser<Guid>, IAuditableEntity
    {
        #region Constructor

        public UserApp() { }

        #endregion

        #region Attributes

        /// <summary>
        /// Override UserName from IdentityUser.
        /// </summary>
        public override string? UserName { get; set; } = default;

        /// <summary>
        /// Override Email from IdentityUser to set required.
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
        /// User verification.
        /// </summary>
        public bool IsVerified { get; set; }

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
        /// Hash to validate user token.
        /// </summary>
        public string? RefreshToken { get; set; }

        // <summary>
        /// Last platform of login.
        /// </summary>
        public string? LastLoginOS { get; set; }

        /// <summary>
        /// Phone1
        /// </summary>
        public string? Phone1 { get; set; }

        /// <summary>
        /// Phone2
        /// </summary>
        public string? Phone2 { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public bool Status { get; set; }

        #endregion

        #region Relationships

        /// <summary>
        /// Person identifier.
        /// </summary>
        public Guid PersonId { get; set; } = default!;

        /// <summary>
        /// Person information.
        /// </summary>
        public Person? Person { get; set; }

        /// <summary>
        /// Person UserType Info.
        /// </summary>
        public UserTypeEnum UserType { get; set; }

        /// <summary>
        /// List of claims for the user.
        /// </summary>
        public IEnumerable<UserClaim> UserAppClaims { get; set; } = new List<UserClaim>();

        #endregion
    }
}
