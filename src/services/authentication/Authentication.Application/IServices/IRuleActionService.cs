namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;
    using Core.Application.IServices;

    /// <summary>
    /// Service interface to manage the RuleAction information.
    /// </summary>
    public interface IRuleActionService : IService<RuleActionModel>
    {
        /// <summary>
        ///  Get RuleActions by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>RuleActions list according to the page.</returns>
        Task<IEnumerable<RuleActionModel>> GetPaginated(int pageSize, int pageIndex, string filter);

    }
}
