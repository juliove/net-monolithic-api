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

    public class RuleActionRepository : Repository<RuleAction>, IRuleActionRepository
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<RuleAction> _entities;

        #endregion

        #region Constructor
        public RuleActionRepository(ContextDB context) : base(context)
        {
            _context = context;
            _entities = _context.Set<RuleAction>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get a RuleAction.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <returns>A User.</returns>
        public override async Task<RuleAction> Get(Guid id)
        {
            try
            {
                var entity = await _entities.Where(p => p.Id == id)
                                            .Include(a => a.Action)
                                            .Include(r => r.Rule)
                                            .Include(ro => ro.Role)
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
        /// Get all RuleActions by pagined.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <returns>RuleActions list</returns>
        public async Task<IEnumerable<RuleAction>> GetPaginated(int pageSize, int pageIndex, string filter)
        {
            try
            {
                return await _entities.AsQueryable<RuleAction>()
                             .Where(c=>c.RoleId == (new Guid(filter) ))
                             .OrderBy(c => c.Id)
                             .Skip(pageSize * pageIndex)
                             .Take(pageSize)
                             .Select(p => new RuleAction
                             {
                                 ActionId = p.ActionId,
                                 Id = p.Id,
                                 CreatedAt = p.CreatedAt,
                                 CreatedBy = p.CreatedBy,
                                 Rule = p.Rule,
                                 Role = p.Role,
                                 Action = p.Action
                             }).AsNoTracking().
                             ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        #endregion

    }
}
