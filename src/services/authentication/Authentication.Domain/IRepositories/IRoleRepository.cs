namespace Authentication.Domain.IRepositories
{
    using Authentication.Domain.Entities;
    using Core.Domain.IRepository;

    public interface IRoleRepository : IRepository<Role>
    {
        /// <summary>
        /// Get all Roles by paged.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Roles list</returns>
        Task<IEnumerable<Role>> GetPaginated(int pageSize, int pageIndex, string filter, bool? isActive = null);
        /// <summary>
        /// Get all Roles 

        /// <summary>
        /// Obtiene todos los roles.
        /// </summary>
        new Task<IEnumerable<Role>> GetAll();

        /// <summary>
        /// Obtains the total number of roles.
        /// </summary>
        new Task<int> GetTotalCount();

        /// <summary>
        /// Verify if exist role name.
        /// </summary>
        /// <param name="userName">role name to search.</param>
        /// <returns>True if role is already exists.</returns>
        Task<Role?> GetByRoleName(string userName);

        /// <summary>
        /// Verify if exist role by code.
        /// </summary>
        /// <param name="roleCode">Role code</param>
        /// <returns>Role entity</returns>
        Task<Role?> GetByRoleCode(string roleCode);
    }
}
