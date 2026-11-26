namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;
    using Core.Application.IServices;

    /// <summary>
    /// Service interface to manage the mobile user information.
    /// </summary>
    public interface IUserAppService : IService<UserAppModel>
    {
        #region Methods

        /// <summary>
        /// Get current user.
        /// </summary>
        /// <returns>User entity</returns>
        Task<UserAppModel> GetCurrentUserEntity();

        /// <summary>
        /// Get users by page.
        /// </summary>
        /// <returns>IEnumerable Users list</returns>
        Task<IEnumerable<UserAppModel>> GetAllPaginated(int pageSize, int pageIndex, string filter, string personId, string companyId);

        #endregion
    }
}
