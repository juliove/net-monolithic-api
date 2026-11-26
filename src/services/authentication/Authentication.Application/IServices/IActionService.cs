namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;
    using Core.Application.IServices;

    /// <summary>
    /// Service interface to manage the Action information.
    /// </summary>
    public interface IActionService : IService<ActionModel>
    {
        /// <summary>
        ///  Get Actions by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <returns>Actions list according to the page.</returns>
        Task<IEnumerable<ActionModel>> GetPaginated(int pageSize, int pageIndex);
    }
}
