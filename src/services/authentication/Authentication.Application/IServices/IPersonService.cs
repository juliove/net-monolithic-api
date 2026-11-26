namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;
    using Core.Application.IServices;

    /// <summary>
    /// Service interface to manage the person information.
    /// </summary>
    public interface IPersonService : IService<PersonModel>
    {
        /// <summary>
        ///  Get person by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Person list according to the page.</returns>
        Task<IEnumerable<PersonModel>> GetPaginated(int pageSize, int pageIndex, string filter);
    }
}
