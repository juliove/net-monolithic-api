namespace Authentication.Domain.Entities
{
    using System.Security.Claims;

    /// <summary>
    /// User claim entity to apps mobiles.
    /// </summary>
    public class UserClaim
    {
        #region Constructor

        public UserClaim()
        {
        }
        public UserClaim(string type, string value) {
            ClaimType = type;
            ClaimValue = value;
        }

        #endregion

        #region Atributes

        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the primary key of the user associated with this claim.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Gets or sets the claim type for this claim.
        /// </summary>
        public string ClaimType { get; set; } = default!;

        /// <summary>
        /// Gets or sets the claim value for this claim.
        /// </summary>
        public string ClaimValue { get; set; } = default!;

        /// <summary>
        /// Converts the entity into a Claim instance.
        /// </summary>
        /// <returns>Claim.</returns>
        public Claim ToClaim()
        {
            return new Claim(ClaimType, ClaimValue);
        }

        /// <summary>
        /// Reads the type and value from the Claim.
        /// </summary>
        /// <param name="claim">Claim</param>
        public void InitializeFromClaim(Claim claim)
        {
            ClaimType = claim.Type;
            ClaimValue = claim.Value;
        }

        #endregion

        #region Relationships

        /// <summary>
        /// User associated with this claim.
        /// </summary>
        public UserApp? User { get; set; }

        #endregion

    }
}
