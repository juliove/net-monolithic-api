namespace Core.Application.IServices
{
    /// <summary>
    /// IService interface to manage the base functions.
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    public interface IService<TModel>
    {
        #region Methods

        /// <summary>
        /// Function base to get a record by identifier.
        /// </summary>
        /// <param name="id">Record identifier.</param>
        /// <returns>A record.</returns>
        Task<TModel> Get(Guid id);

        /// <summary>
        /// Function base to get all records.
        /// </summary>
        /// <returns>Records list.</returns>
        Task<IEnumerable<TModel>> GetAll();

        /// <summary>
        /// Function base to get records total count.
        /// </summary>
        Task<int> GetTotalCount();

        /// <summary>
        /// Function base to add a new record.
        /// </summary>
        /// <param name="model">Record to add.</param>
        /// <returns>The record added.</returns>
        Task<TModel> Insert(TModel model);

        /// <summary>
        /// Function base to update a record.
        /// </summary>
        /// <param name="model">Record to update.</param>
        /// <returns>The record modified.</returns>
        Task<TModel> Update(TModel model);

        /// <summary>
        /// Function base to delete a record.
        /// </summary>
        /// <param name="model">Record to delete.</param>
        /// <returns>True if the record was deleted.</returns>
        Task<bool> Delete(Guid id);

        #endregion
    }
}