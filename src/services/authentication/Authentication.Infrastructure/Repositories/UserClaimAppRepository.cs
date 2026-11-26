namespace Authentication.Infrastructure.Repositories
{
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using Authentication.Infrastructure.Persistence;
    using Core.Domain.IEntities;
    using DataContext;
    using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Threading;

    public class UserClaimAppRepository : Repository<UserClaim>, IUserClaimAppRepository
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<UserClaim> _entities;

        #endregion

        #region Constructor
        public UserClaimAppRepository(ContextDB context) : base(context)
        {
            _context = context;
            _entities = _context.Set<UserClaim>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the specified claims to the mobile user.
        /// </summary>
        /// <param name="user">User mobile.</param>
        /// <param name="claims">User claims</param>
        /// <returns>True if the claims will be added</returns>
        public async Task<bool> AddClaimsAsync(UserApp user, List<UserClaim> claims)
        {
            if (claims is null)
                throw new ArgumentNullException(nameof(Claim));

            claims.ForEach(item =>
            {
                item.UserId = user.Id;
            });
            await _entities.AddRangeAsync(claims);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveClaimsAsync(UserApp user, List<Claim> claims)
        {
            if (claims is null)
                throw new ArgumentNullException(nameof(claims));

            var userClaims = await _entities.Where(uc => uc.UserId == user.Id).ToListAsync();
            var toRemove = userClaims.Where(uc => claims.Any(c =>
                c.Type == uc.ClaimType && c.Value == uc.ClaimValue)).ToList();
            _entities.RemoveRange(toRemove);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion
    }
}
