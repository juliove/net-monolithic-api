namespace Authentication.Domain.IRepositories
{
    using Authentication.Domain.Entities;
    using Core.Domain.IRepository;

    public interface IPersonRepository : IRepository<Person>
    {
        #region Methods

        /// <summary>
        /// Get all Persons by pagination.
        /// </summary>
        /// <param name="pageSize">Page Size</param>
        /// <param name="pageIndex">Page Index</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Persons list</returns>
        Task<IEnumerable<Person>> GetPaginated(int pageSize, int pageIndex, string filter);

        /// <summary>
        /// Get a Person according your identification.
        /// </summary>
        /// <param name="biometricId">Person biometricId.</param>
        /// <returns>A Person.</returns>
        Task<Person?> GetByBiometricId(string biometricId);

        /// <summary>
        /// Obtain total count of persons.
        /// </summary>
        new Task<int> GetTotalCount();

        #endregion
    }
}
