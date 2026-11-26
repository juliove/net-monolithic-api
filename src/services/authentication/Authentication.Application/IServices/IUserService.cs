namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;
    using Core.Application.IServices;

    /// <summary>
    /// Service interface to manage the user information.
    /// </summary>
    public interface IUserService : IService<UserBOModel>
    {
        #region Methods

        /// <summary>
        /// Get current user.
        /// </summary>
        /// <returns>User entity</returns>
        Task<UserBOModel> GetCurrentUserEntity();

        /// <summary>
        ///  Get users by page.
        /// </summary>
        /// <param name="pageSize">The page size.</param>
        /// <param name="pageIndex">The page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <param name="role">The user role.</param>
        /// <param name="status">The user status.</param>
        /// <param name="personId">The person Id.</param>
        /// <returns>IEnumerable User list.</returns>
        Task<IEnumerable<UserBOModel>> GetAllPaginated(int pageSize, int pageIndex,
                                                       string filter, string role, string status, string personId);

        /// <summary>
        /// Gets a User by email.
        /// </summary>
        /// <param name="email">Email identifier</param>
        /// <returns>User model</returns>
        Task<UserBOModel> GetByEmail(string email);

        #endregion
    }
}
