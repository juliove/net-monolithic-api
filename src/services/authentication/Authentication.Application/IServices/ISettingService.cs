namespace Authentication.Application.IServices
{
    using Authentication.Application.Models;

    /// <summary>
    /// Service interface to manage the setting information.
    /// </summary>
    public interface ISettingService
    {
        #region Method

        /// <summary>
        /// Get first or last created
        /// </summary>
        /// <returns> Return last record </returns>
        Task<SettingModel> Get();

        /// <summary>
        ///  it is method to gets data through http request
        ///  so, It passed to repository database
        /// </summary>
        /// <returns> return setting id</returns>
        ///
        Task<SettingModel> Update(SettingModel setting);


        #endregion
    }
}
