namespace Authentication.Domain.IRepositories
{
    using Authentication.Domain.Entities;
    using Core.Domain.IRepository;

    /// <summary>
    /// Repository interface to users.
    /// </summary>
    public interface IUserRepository : IRepository<UserBO>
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
        Task<UserBO?> GetByEmail(string userEmail);

        /// <summary>
        /// Get user by email with Person and Role included for login.
        /// </summary>
        /// <param name="userEmail">User email.</param>
        /// <returns>User with includes or null.</returns>
        Task<UserBO?> GetLoginByEmailAsync(string userEmail);

        /// <summary>
        /// Load permission data (RuleActions with Rule and Action) for a role.
        /// </summary>
        /// <param name="roleId">Role identifier.</param>
        /// <returns>List of RuleActions with includes.</returns>
        Task<List<RuleAction>> GetPermissionsByRoleIdAsync(Guid roleId);

        /// <summary>
        /// Get users by pages.
        /// </summary>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="pageIndex">Page Index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <param name="role">The user role.</param>
        /// <param name="status">The user status.</param>
        /// <param name="personId">The Id of a person.</param>
        /// <returns>Users list according to the page.</returns>
        Task<IEnumerable<UserBO>> GetPaginated(int pageSize, int pageIndex, string filter, string role, string status, string personId);

        /// <summary>
        /// Obtains total number of users.
        /// </summary>
        new Task<int> GetTotalCount();

        /// <summary>
        /// Get users by filter and page.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">Filters to search(FirstName, LastName and UserName).</param>
        /// <returns>Users list according to the page and filter.</returns>
        Task<IEnumerable<UserBO>> GetAllFilter(int pageSize, int pageIndex, string filter);

        #endregion
    }
}
