namespace Authentication.Domain.IRepositories
{
    using Authentication.Domain.Entities;
    using Core.Domain.IRepository;

    /// <summary>
    /// Repository interface to manage the Setting information.
    /// </summary>
    public interface ISettingRepository : IRepository<Setting>
    {

        /// <summary>
        /// Get setting.
        /// </summary>
        /// <returns>Setting values.</returns>
        Task<Setting> GetUnique();
    }
}
