namespace Authentication.Domain.IRepositories
{
    using Authentication.Domain.Entities;
    using Core.Domain.IRepository;

    public interface IRuleRepository : IRepository<Rule>
    {
        /// <summary>
        /// Get all Rules by pagined.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Roles list</returns>
        Task<IEnumerable<Rule>> GetPaginated(int pageSize, int pageIndex);

        /// <summary>
        /// Obtain total number of rules.
        /// </summary>
        new Task<int> GetTotalCount();
    }
}
