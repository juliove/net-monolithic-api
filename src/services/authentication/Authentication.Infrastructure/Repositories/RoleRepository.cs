namespace Authentication.Infrastructure.Repositories
{
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using Authentication.Infrastructure.Persistence;
    using DataContext;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.ObjectModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class RoleRepository : Repository<Role>, IRoleRepository
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<Role> _entities;

        #endregion

        #region Constructor
        public RoleRepository(ContextDB context) : base(context)
        {
            _context = context;
            _entities = _context.Set<Role>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get a role.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <returns>A User.</returns>
        public override async Task<Role> Get(Guid id)
        {
            try
            {
                var entity = await _entities.Where(p => p.Id == id)
                                            .Include(r => r.RuleActions)
                                                .ThenInclude(ra => ra.Rule)
                                            .Include(r => r.RuleActions)
                                                .ThenInclude(ra => ra.Action)
                                             .Include(r => r.Users)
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
        /// Get all Roles by paged.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <param name="filter">Filter to search for</param>
        /// <returns>Roles list</returns>
        public async Task<IEnumerable<Role>> GetPaginated(int pageSize, int pageIndex, string filter, bool? isActive = null)
        {
            try
            {
                return await _entities.AsQueryable<Role>()
                             .Where(c => c.Name!.ToLower().Contains(filter.ToLower()) && (c.IsActive == isActive || isActive == null))
                             .OrderBy(c => c.Name)
                             .Skip(pageSize * pageIndex)
                             .Take(pageSize)
                             .Select(p => new Role
                             {
                                 Id = p.Id,
                                 Name = p.Name,
                                 CreatedAt = p.CreatedAt,
                                 CreatedBy = p.CreatedBy,
                                 IsActive = p.IsActive,
                                 Code = p.Code,
                                 RuleActions = p.RuleActions.Select(ra => new RuleAction
                                 {
                                     Id = ra.Id,
                                     RuleId = ra.RuleId,
                                     ActionId = ra.ActionId,
                                     CreatedBy = ra.CreatedBy,
                                     CreatedAt = ra.CreatedAt,
                                     Rule = new Rule
                                     {
                                         Id = ra.Rule.Id,
                                         Code = ra.Rule.Code,
                                         Name = ra.Rule.Name,
                                         Url = ra.Rule.Url,
                                         Module = ra.Rule.Module,
                                         Parent = ra.Rule.Parent,
                                         Level = ra.Rule.Level,
                                         Order = ra.Rule.Order,
                                         Icon = ra.Rule.Icon,
                                         CreatedBy = ra.CreatedBy,
                                         CreatedAt = ra.CreatedAt
                                     },
                                     Action = new Action
                                     {
                                         Id = ra.Action.Id,
                                         Name = ra.Action.Name,
                                         Code = ra.Action.Code,
                                         CreatedAt = ra.CreatedAt,
                                         CreatedBy = ra.CreatedBy
                                     }
                                 }).ToList()

                             }).AsNoTracking().
                             ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Verify if exist role by name.
        /// </summary>
        /// <param name="roleName">Role name</param>
        /// <returns>Role entity</returns>
        public async Task<Role?> GetByRoleName(string roleName)
        {
            try
            {
                return await _entities.Where(c => c.Name!.ToUpper().Equals(roleName.ToUpper()))
                                      .Include(r => r.RuleActions)
                                            .ThenInclude(ra => ra.Rule)
                                      .Include(r => r.RuleActions)
                                            .ThenInclude(ra => ra.Action)
                                      .FirstOrDefaultAsync();

            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Verify if exist role by code.
        /// </summary>
        /// <param name="roleCode">Role code</param>
        /// <returns>Role entity</returns>
        public async Task<Role?> GetByRoleCode(string roleCode)
        {
            try
            {
                return await _entities.Where(c => c.Code.ToUpper().Equals(roleCode.ToUpper()))
                                      .FirstOrDefaultAsync();

            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        #endregion

    }
}
