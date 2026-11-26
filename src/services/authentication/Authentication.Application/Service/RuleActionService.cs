namespace Authentication.Application.Service
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using AutoMapper;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Service class to manage the RuleAction information.
    /// </summary>
    public class RuleActionService : IRuleActionService
    {
        #region Variables

        private readonly IRuleActionRepository _RuleActionRepository;
        private readonly IMapper _mapper;

        #endregion

        #region Constructor

        public RuleActionService(IRuleActionRepository RuleActionRepository,
                           IMapper mapper
                           )
        {
            _RuleActionRepository = RuleActionRepository;
            _mapper = mapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets a RuleAction by id.
        /// </summary>
        /// <param name="id">RuleAction identifier</param>
        /// <returns>RuleAction model</returns>
        public async Task<RuleActionModel> Get(Guid id)
        {
            var RuleAction = await _RuleActionRepository.Get(id);
            var RuleActionModel = _mapper.Map<RuleActionModel>(RuleAction);
            return RuleActionModel;
        }

        /// <summary>
        /// Gets all RuleActions.
        /// </summary>
        /// <returns>IEnumerable RuleAction</returns>
        public async Task<IEnumerable<RuleActionModel>> GetAll()
        {
            IEnumerable<RuleAction> RuleAction = await _RuleActionRepository.GetAll();
            return RuleAction.Select(c => _mapper.Map<RuleActionModel>(c));
        }

        /// <summary>
        /// Get Total Count.
        /// </summary>
        public async Task<int> GetTotalCount()
        {
            return await _RuleActionRepository.GetTotalCount();
        }

        /// <summary>
        ///  Get RuleActions by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>RuleActions list according to the page.</returns>
        public async Task<IEnumerable<RuleActionModel>> GetPaginated(int pageSize, int pageIndex, string filter)
        {
            IEnumerable<RuleAction> RuleActions = await _RuleActionRepository.GetPaginated(pageSize, pageIndex, filter);
            return RuleActions.Select(c => _mapper.Map<RuleActionModel>(c));
        }

        /// <summary>
        /// Add new RuleAction.
        /// </summary>
        /// <param name="RuleActionModel">The RuleAction model.</param>
        /// <returns>A RuleActionModel.</returns>
        public async Task<RuleActionModel> Insert(RuleActionModel RuleActionModel)
        {
            RuleAction RuleAction = _mapper.Map<RuleAction>(RuleActionModel);
            string errors = await _validateRuleAction(RuleAction, true);

            if (errors != "")
                throw new ValidationException(errors);

            var userResult = await _RuleActionRepository.Insert(RuleAction);
            RuleActionModel.Id = userResult.Id;
            return RuleActionModel;
        }

        /// <summary>
        /// Update a RuleAction.
        /// </summary>
        /// <param name="RuleActionModel">The RuleAction Model.</param>
        /// <returns>A RuleActionModel.</returns>
        public async Task<RuleActionModel> Update(RuleActionModel RuleActionModel)
        {
            var RuleActionEntity = await _RuleActionRepository.Get(RuleActionModel.Id);
            string errors = await _validateRuleAction(RuleActionEntity, false);

            if (errors != "")
                throw new ValidationException(errors);

            _mapper.Map(RuleActionModel, RuleActionEntity);
            await _RuleActionRepository.Update(RuleActionEntity);
            return RuleActionModel;
        }

        /// <summary>
        /// Remove a RuleAction by identifier.
        /// </summary>
        /// <param name="id">RuleAction identifier</param>
        /// <returns>True if the RuleAction is delete</returns>
        public async Task<bool> Delete(Guid id)
        {
            var RuleAction = await _RuleActionRepository.Get(id);
            if (RuleAction == null)
                return false;
            await _RuleActionRepository.Delete(RuleAction);
            return true;
        }

        #endregion Methods

        #region Private Methods

        /// <summary>
        /// Validate RuleAction model.
        /// </summary>
        /// <param name="RuleAction">RuleAction entity</param>
        /// <param name="isNew">Indicate if RuleAction is new</param>
        /// <returns>Errors list</returns>
        private async Task<string> _validateRuleAction(RuleAction RuleAction, bool isNew)
        {
            List<string> errors = new List<string>();
            if (isNew)
            {
                var RuleActionEntity = await _RuleActionRepository.Get(RuleAction.Id);
                if (RuleActionEntity is not null)
                    errors.Add("RuleActionExists");
            }
            else
            {
                var RuleActionEntity = await _RuleActionRepository.Get(RuleAction.Id);
                if (RuleActionEntity is null)
                    errors.Add("RuleActionNotExists");
            }

            return errors.Any() ? errors.Aggregate((c, n) => c + "*" + n) : "";
        }

        #endregion
    }
}
