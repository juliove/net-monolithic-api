namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Core.Application.IServices;

    /// <summary>
    /// Service interface to manage the Rule information.
    /// </summary>
    public interface IRuleService : IService<RuleModel>
    {
        /// <summary>
        ///  Get Rules by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <returns>Rules list according to the page.</returns>
        Task<IEnumerable<RuleModel>> GetPaginated(int pageSize, int pageIndex);

    }
}
