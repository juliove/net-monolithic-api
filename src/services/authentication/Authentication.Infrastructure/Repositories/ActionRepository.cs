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

    public class ActionRepository : Repository<Action>, IActionRepository
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<Action> _entities;

        #endregion

        #region Constructor
        public ActionRepository(ContextDB context) : base(context)
        {
            _context = context;
            _entities = _context.Set<Action>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get a Action.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <returns>A User.</returns>
        public override async Task<Action> Get(Guid id)
        {
            try
            {
                var entity = await _entities.Where(p => p.Id == id)
                                            .Include(r => r.RuleActions)
                                            .ThenInclude(r=>r.Role)
                                            .FirstOrDefaultAsync();
                if (entity is null)
                    throw new KeyNotFoundException($"{nameof(Action)}NotFound");

                return entity;
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Get all Actions by pagined.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <returns>Actions list</returns>
        public async Task<IEnumerable<Action>> GetPaginated(int pageSize, int pageIndex)
        {
            try
            {
                return await _entities.AsQueryable<Action>()
                             .OrderBy(c => c.CreatedAt)
                             .Skip(pageSize * pageIndex)
                             .Take(pageSize)
                             .Select(p => new Action
                             {
                                 Id = p.Id,
                                 Name = p.Name,
                                 Code = p.Code,
                                 CreatedAt = p.CreatedAt,
                                 CreatedBy = p.CreatedBy

                             }).AsNoTracking().
                             ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Verify if exist Action.
        /// </summary>
        /// <param name="ActionName">Action entity</param>
        /// <returns>Action entity</returns>
        public async Task<Action> GetByActionName(string ActionName)
        {
            try
            {
                return await _entities.Where(c => c.Name.ToUpper().Equals(ActionName.ToUpper()))
                                      .Include(r => r.RuleActions)
                                            .ThenInclude(ra => ra.Role)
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
