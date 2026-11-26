namespace Authentication.Infrastructure.Repositories
{
    using Core.Domain.IRepository;
    using DataContext;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Repository abstract class with base functions.
    /// </summary>
    /// <typeparam name="TEntity">Define any entity.</typeparam>
    public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<TEntity> _entities;

        #endregion

        #region Constructor

        protected Repository(ContextDB context)
        {
            _context = context;
            _entities = _context.Set<TEntity>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Function base to get a record by identifier.
        /// </summary>
        /// <param name="id">Record identifier.</param>
        /// <returns>A record.</returns>
        public virtual async Task<TEntity> Get(Guid id)
        {
            var entity = await _entities.FindAsync(id);
            if (entity is null)
                throw new KeyNotFoundException($"{typeof(TEntity).Name}NotFound");
            return entity;
        }

        /// <summary>
        /// Function base to get all records.
        /// </summary>
        /// <returns>Records list.</returns>
        public virtual async Task<IEnumerable<TEntity>> GetAll()
        {
            return await _entities.AsNoTracking().ToListAsync();
        }

        /// <summary>
        /// Function base to get total count records.
        /// </summary>
        /// <returns>Records list.</returns>
        public virtual async Task<int> GetTotalCount()
        {
            return await _entities.AsNoTracking().CountAsync();
        }

        /// <summary>
        /// Function base to add a new record.
        /// </summary>
        /// <param name="entity">Record to add.</param>
        /// <returns>The record added.</returns>
        /// <exception cref="ArgumentNullException">An exception if the record not exist.</exception>
        public virtual async Task<TEntity> Insert(TEntity entity)
        {
            if (entity is null)
                throw new ArgumentNullException(nameof(entity));
            await _entities.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        /// <summary>
        /// Function base to update a record.
        /// </summary>
        /// <param name="entity">Record to update.</param>
        /// <returns>The record modified.</returns>
        /// <exception cref="ArgumentNullException">An exception if the record not exist.</exception>
        public virtual async Task<TEntity> Update(TEntity entity)
        {
            if (entity is null)
                throw new ArgumentNullException(nameof(entity));
            _entities.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        /// <summary>
        /// Function base to delete a record.
        /// </summary>
        /// <param name="entity">Record to delete.</param>
        /// <returns>True if the record was deleted.</returns>
        /// <exception cref="ArgumentNullException">An exception if the record not exist.</exception>
        public virtual async Task<bool> Delete(TEntity entity)
        {
            if (entity is null)
                throw new ArgumentNullException(nameof(entity));

            _entities.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion
    }
}

