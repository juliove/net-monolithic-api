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

    public class RuleRepository : Repository<Rule>, IRuleRepository
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<Rule> _entities;

        #endregion

        #region Constructor
        public RuleRepository(ContextDB context) : base(context)
        {
            _context = context;
            _entities = _context.Set<Rule>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get a Rule.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <returns>A User.</returns>
        public override async Task<Rule> Get(Guid id)
        {
            try
            {
                var entity = await _entities.Where(p => p.Id == id)
                                            .Include(r => r.RuleActions)
                                                .ThenInclude(ra => ra.Rule)
                                            .Include(r => r.RuleActions)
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
        /// Get all Rules by pagined.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <returns>Rules list</returns>
        public async Task<IEnumerable<Rule>> GetPaginated(int pageSize, int pageIndex)
        {
            try
            {
                return await _entities.AsQueryable<Rule>()
                             .OrderBy(c => c.CreatedAt)
                             .Skip(pageSize * pageIndex)
                             .Take(pageSize)
                             .Select(p => new Rule
                             {
                                 Id = p.Id,
                                 Name = p.Name,
                                 CreatedAt = p.CreatedAt,
                                 CreatedBy = p.CreatedBy,
                                 Parent = p.Parent,
                                 Level = p.Level,
                                 Order = p.Order,
                                 Code = p.Code,
                                 Url = p.Url,
                                 Module = p.Module,
                                 Icon = p.Icon,
                                 RuleActions = p.RuleActions.Select(ra => new RuleAction
                                 {
                                     Id = ra.Id,
                                     RuleId = ra.RuleId,
                                     RoleId = ra.RoleId,
                                     ActionId = ra.ActionId,
                                     Action = new Action
                                     {
                                         Id = ra.Action.Id,
                                         Name = ra.Action.Name,
                                         Code = ra.Action.Code
                                     },
                                     Role = new Role
                                     {
                                         Id = ra.Role!.Id,
                                         Name = ra.Role.Name,
                                         IsActive = ra.Role.IsActive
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
        /// Get all Rules by pagined.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <returns>Rules list</returns>
        public override async Task<IEnumerable<Rule>> GetAll()
        {
            try
            {
                return await _entities.AsQueryable<Rule>()
                             .OrderBy(c => c.CreatedAt)
                             .Select(p => new Rule
                             {
                                 Id = p.Id,
                                 Name = p.Name,
                                 CreatedAt = p.CreatedAt,
                                 CreatedBy = p.CreatedBy,
                                 Parent = p.Parent,
                                 Level = p.Level,
                                 Order = p.Order,
                                 RuleActions = p.RuleActions.Select(ra => new RuleAction
                                 {
                                     Id = ra.Id,
                                     RuleId = ra.RuleId,
                                     RoleId = ra.RoleId,
                                     ActionId = ra.ActionId,
                                     Action = new Action
                                     {
                                         Id = ra.Action.Id,
                                         Name = ra.Action.Name,
                                         Code = ra.Action.Code
                                     },
                                     Role = new Role
                                     {
                                         Id = ra.Role!.Id,
                                         Name = ra.Role.Name,
                                         IsActive = ra.Role.IsActive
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
        /// Verify if exist Rule.
        /// </summary>
        /// <param name="RuleName">Rule entity</param>
        /// <returns>Rule entity</returns>
        public async Task<Rule> GetByRuleName(string RuleName)
        {
            try
            {
                return await _entities.Where(c => c.Name.ToUpper().Equals(RuleName.ToUpper()))
                                      .Include(r => r.RuleActions)
                                            .ThenInclude(ra => ra.Rule)
                                      .Include(r => r.RuleActions)
                                            .ThenInclude(ra => ra.Action)
                                      .FirstAsync();
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        #endregion

    }
}
