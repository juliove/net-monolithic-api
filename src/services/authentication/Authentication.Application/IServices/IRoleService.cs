namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;
    using Core.Application.IServices;

    /// <summary>
    /// Service interface to manage the role information.
    /// </summary>
    public interface IRoleService : IService<RoleModel>
    {
        /// <summary>
        ///  Get roles by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Roles list according to the page.</returns>
        Task<IEnumerable<RoleModel>> GetPaginated(int pageSize, int pageIndex, string filter, bool? isActive = null);

    }
}
