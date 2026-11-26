namespace Authentication.Infrastructure.Repositories
{
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using Authentication.Infrastructure.Persistence;
    using DataContext;
    using Microsoft.EntityFrameworkCore;
    using System.ComponentModel.DataAnnotations;
    using System.Data;
    using System.Linq;

    /// <summary>
    /// Repository class to users.
    /// </summary>
    public class UserRepository : Repository<UserBO>, IUserRepository
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<UserBO> _entities;

        #endregion

        #region Constructor
        public UserRepository(ContextDB context) : base(context)
        {
            _context = context;
            _entities = _context.Set<UserBO>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get a user including Person.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <returns>A User.</returns>
        public override async Task<UserBO> Get(Guid id)
        {
            try
            {
                var entity = await _entities.Where(p => p.Id == id)
                                            .Include(c => c.Person)
                                            .Include(d => d.Role)
                                                .ThenInclude(d => d!.RuleActions)
                                                .ThenInclude(ra => ra.Rule)
                                            .Include(d => d.Role)
                                                .ThenInclude(d => d!.RuleActions)
                                                .ThenInclude(ra => ra.Action)
                                            .FirstOrDefaultAsync();
                if (entity is null)
                    throw new ArgumentNullException(nameof(entity));

                return entity;
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Verify if exist user's name.
        /// </summary>
        /// <param name="userName">User name to search.</param>
        /// <returns>True if user is already exists.</returns>
        public async Task<bool> GetByUserName(string userName)
        {
            try
            {
                var user = await _entities.Where(p => (p.UserName!.ToUpper()
                                          .Equals(userName.ToUpper())))
                                          .FirstOrDefaultAsync();
                if (user is null)
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Verify if exist user's email.
        /// </summary>
        /// <param name="userEmail">User email to search</param>
        /// <returns>True if user is already exists.</returns>
        public async Task<UserBO?> GetByEmail(string userEmail)
        {
            try
            {
                var userEntity = await _entities.Where(p => (p.Email!.ToUpper()
                                                .Equals(userEmail.ToUpper())))
                                                .FirstOrDefaultAsync();
                if (userEntity is null)
                    return null;
                return userEntity;
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        public async Task<UserBO?> GetLoginByEmailAsync(string userEmail)
        {
            return await _entities.Where(p => p.NormalizedEmail!.Equals(userEmail.ToUpper()))
                                  .Include(c => c.Person)
                                  .Include(d => d.Role)
                                  .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Load permission data (RuleActions with Rule and Action) for a role.
        /// </summary>
        public async Task<List<RuleAction>> GetPermissionsByRoleIdAsync(Guid roleId)
        {
            return await _context.Set<RuleAction>()
                                 .Where(ra => ra.RoleId == roleId)
                                 .Include(ra => ra.Rule)
                                 .Include(ra => ra.Action)
                                 .AsNoTracking()
                                 .ToListAsync();
        }

        /// <summary>
        /// Get users by pages.
        /// </summary>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="pageIndex">Page Index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <param name="role">The user role.</param>
        /// <param name="status">The user status.</param>
        /// <returns>Users list according to the page.</returns>
        public async Task<IEnumerable<UserBO>> GetPaginated(int pageSize, int pageIndex, string filter, string role, string status, string person)
        {
            try
            {
                Guid roleId;
                Guid personId;

                Guid.TryParse(role, out roleId);
                Guid.TryParse(person, out personId);

                return await _entities
                      .Where(c => (c.Person.Name.ToLower().Contains(filter.ToLower()) ||
                                   c.Person.LastName.ToLower().Contains(filter.ToLower()) ||
                                   c.Email!.ToLower().Contains(filter.ToLower())) &&
                                   (status != "" ? (c.IsActive == (status == "1" ? true : false)) : (c.IsActive == c.IsActive)) &&
                                   (roleId != Guid.Empty ? c.RoleId == roleId : c.RoleId == c.RoleId) &&
                                   (personId != Guid.Empty ? c.PersonId == personId : c.PersonId == c.PersonId)
                                  )
                      .Include(i => i.Person)
                      .Include(i => i.Role)
                      .OrderBy(c => c.Person.Name)
                      .Skip(pageSize * pageIndex)
                      .Take(pageSize)
                      .AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Get users by filter and page.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">Filters to search(FirstName, LastName and UserName).</param>
        /// <returns>Users list according to the page and filter.</returns>
        public async Task<IEnumerable<UserBO>> GetAllFilter(int pageSize, int pageIndex, string filter)
        {
            try
            {
                return await _entities.Where(c => (c.Person.Name.ToLower().Contains(filter.ToLower()) ||
                                                 c.Person.LastName.ToLower().Contains(filter.ToLower()) ||
                                                 c.UserName!.ToLower().Contains(filter.
                                                 ToLower())))
                                    .OrderBy(c => c.UserName)
                                    .Skip(pageSize * pageIndex)
                                    .Take(pageSize)
                                    .AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        #endregion
    }
}
