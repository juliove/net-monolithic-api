namespace Authentication.Domain.IRepositories
{
    using Authentication.Domain.Entities;
    using Core.Domain.IRepository;
    using System.Security.Claims;

    public interface IUserClaimAppRepository : IRepository<UserClaim>
    {
        #region Methods

        /// <summary>
        /// Adds the specified claims to the mobile user.
        /// </summary>
        /// <param name="user">User mobile.</param>
        /// <param name="claims">User claims</param>
        /// <returns>True if the claims will be added</returns>
        Task<bool> AddClaimsAsync(UserApp user, List<UserClaim> claims);

        Task<bool> RemoveClaimsAsync(UserApp user, List<Claim> claims);

        #endregion
    }
}
