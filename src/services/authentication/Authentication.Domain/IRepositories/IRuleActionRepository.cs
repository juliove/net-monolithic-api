namespace Authentication.Domain.IRepositories
{
    using Authentication.Domain.Entities;
    using Core.Domain.IRepository;

    public interface IRuleActionRepository : IRepository<RuleAction>
    {
        /// <summary>
        /// Get all RuleActions by pagined and filter.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <param name="filter">filter</param>
        /// <returns>RuleActions list</returns>
        Task<IEnumerable<RuleAction>> GetPaginated(int pageSize, int pageIndex, string filter);

        /// <summary>
        /// Obtain total number of RuleActions.
        /// </summary>
        new Task<int> GetTotalCount();
    }
}
