namespace Authentication.Infrastructure.Repositories
{
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using DataContext;
    using Microsoft.EntityFrameworkCore;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Repository class to Setting.
    /// </summary>
    public class SettingRepository : Repository<Setting>, ISettingRepository
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<Setting> _entities;

        #endregion

        #region Constructor

        public SettingRepository(ContextDB context) : base(context)
        {
            _context = context;
            _entities = _context.Set<Setting>();
        }

        #endregion

        #region

        /// <summary>
        /// Get setting.
        /// </summary>
        /// <returns>Setting values.</returns>
        public async Task<Setting> GetUnique()
        {
            try
            {
                var entity = await _entities.FirstOrDefaultAsync();
                if (entity is null)
                    throw new ArgumentNullException(nameof(entity));
                return entity;
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        #endregion

    }
}
