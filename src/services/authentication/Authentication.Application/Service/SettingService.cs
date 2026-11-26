namespace Authentication.Application.Service
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using AutoMapper;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Service class to manage the setting information.
    /// </summary>
    public class SettingService : ISettingService
    {
        #region Variables

        private readonly ISettingRepository _settingRepository;
        private readonly IMapper _mapper;

        #endregion

        #region Constructor

        public SettingService(ISettingRepository settingRepository,
                           IMapper mapper
                           )
        {
            _settingRepository = settingRepository;
            _mapper = mapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets Setting.
        /// </summary>
        /// <returns>IEnumerable setting</returns>
        public async Task<SettingModel> Get()
        {
            Setting setting = await _settingRepository.GetUnique();
            var settingModel = _mapper.Map<SettingModel>(setting);
            return settingModel;
        }

        /// <summary>
        /// Update a setting.
        /// </summary>
        /// <param name="settingModel">The setting Model.</param>
        /// <returns>A settingModel.</returns>
        public async Task<SettingModel> Update(SettingModel settingModel)
        {
            var SettingEntity = await _settingRepository.Get(settingModel.Id);
            string errors = await _validateSetting(SettingEntity, false);

            if (errors != "")
                throw new ValidationException(errors);

            _mapper.Map(settingModel, SettingEntity);
            await _settingRepository.Update(SettingEntity);
            return settingModel;
        }

        #endregion Methods

        #region Private Methods

        /// <summary>
        /// Validate setting settingModel.
        /// </summary>
        /// <param name="setting">setting entity</param>
        /// <param name="isNew">Indicate if setting is new</param>
        /// <returns>Errors list</returns>
        private async Task<string> _validateSetting(Setting setting, bool isNew)
        {
            List<string> errors = new List<string>();

            var SettingEntity = await _settingRepository.Get(setting.Id);
            if (SettingEntity is null)
                errors.Add("SettingNotExists");

            return errors.Any() ? errors.Aggregate((c, n) => c + "*" + n) : "";
        }

        #endregion
    }
}
