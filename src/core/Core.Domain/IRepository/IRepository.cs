namespace Core.Domain.IRepository
{
    public interface IRepository<TEntity>
    {
        #region Methods

        /// <summary>
        /// Fuction base to get a record by identifier.
        /// </summary>
        /// <param name="id">Record identifier.</param>
        /// <returns>A record.</returns>
        Task<TEntity> Get(Guid id);

        /// <summary>
        /// Fuction base to get all records.
        /// </summary>
        /// <returns>Records list.</returns>
        Task<IEnumerable<TEntity>> GetAll();

        /// <summary>
        /// Obtain total number of records.
        /// </summary>
        Task<int> GetTotalCount();


        /// <summary>
        /// Fuction base to add a new record.
        /// </summary>
        /// <param name="entity">Record to add.</param>
        /// <returns>The record added.</returns>
        Task<TEntity> Insert(TEntity entity);

        /// <summary>
        /// Fuction base to update a record.
        /// </summary>
        /// <param name="entity">Record to update.</param>
        /// <returns>The record modified.</returns>
        Task<TEntity> Update(TEntity entity);

        /// <summary>
        /// Fuction base to delete a record.
        /// </summary>
        /// <param name="entity">Record to delete.</param>
        /// <returns>True if the record was deleted.</returns>
        Task<bool> Delete(TEntity entity);


        #endregion
    }
}
