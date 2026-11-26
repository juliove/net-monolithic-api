namespace Authentication.Domain.IRepositories
{
    using Authentication.Domain.Entities;
    using Core.Domain.IRepository;

    public interface IActionRepository : IRepository<Action>
    {
        /// <summary>
        /// Get all Actions by pagined.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Actions list</returns>
        Task<IEnumerable<Action>> GetPaginated(int pageSize, int pageIndex);

        /// <summary>
        /// Obtain total count of Actions.
        /// </summary>
        new Task<int> GetTotalCount();
    }
}
