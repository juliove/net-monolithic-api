namespace Authentication.Domain.IRepositories
{
    using Authentication.Domain.Entities;
    using Core.Domain.IRepository;

    /// <summary>
    /// Repository interface to mobile users.
    /// </summary>
    public interface IUserAppRepository : IRepository<UserApp>
    {
        #region Methods

        /// <summary>
        /// Verify if exist user's name.
        /// </summary>
        /// <param name="userName">User name to search.</param>
        /// <returns>True if user is already exists.</returns>
        Task<bool> GetByUserName(string userName);

        /// <summary>
        /// Verify if exist user's email.
        /// </summary>
        /// <param name="userEmail">User email to search</param>
        /// <returns>True if user is already exists.</returns>
        Task<bool> GetByEmail(string userEmail);

        /// <summary>
        /// Get mobile user by email with Person included for login.
        /// </summary>
        /// <param name="userEmail">User email.</param>
        /// <returns>User with includes or null.</returns>
        Task<UserApp?> GetLoginByEmailAsync(string userEmail);

        /// <summary>
        /// Get users by pages.
        /// </summary>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="pageIndex">Page Index.</param>
        /// <param name="personId">PersonId.</param>

        /// <returns>Users list according to the page.</returns>
        Task<IEnumerable<UserApp>> GetPaginated(int pageSize, int pageIndex, string filter, string personId, string company);

        /// <summary>
        /// Obtains the total number of users.
        /// </summary>
        new Task<int> GetTotalCount();

        /// <summary>
        /// Get users by filter and page.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">Filters to search(FirstName, LastName and UserName).</param>
        /// 
        /// <returns>Users list according to the page and filter.</returns>
        Task<IEnumerable<UserApp>> GetAllFilter(int pageSize, int pageIndex, string filter);

        #endregion
    }
}
