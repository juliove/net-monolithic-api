namespace Authentication.Application.Service
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using AutoMapper;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Service class to manage the Rule information.
    /// </summary>
    public class RuleService : IRuleService
    {
        #region Variables

        private readonly IRuleRepository _RuleRepository;
        private readonly IMapper _mapper;

        #endregion

        #region Constructor

        public RuleService(IRuleRepository RuleRepository,
                           IMapper mapper
                           )
        {
            _RuleRepository = RuleRepository;
            _mapper = mapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets a Rule by id.
        /// </summary>
        /// <param name="id">Rule identifier</param>
        /// <returns>Rule model</returns>
        public async Task<RuleModel> Get(Guid id)
        {
            var Rule = await _RuleRepository.Get(id);
            var RuleModel = _mapper.Map<RuleModel>(Rule);
            return RuleModel;
        }

        /// <summary>
        /// Gets all Rules.
        /// </summary>
        /// <returns>IEnumerable Rule</returns>
        public async Task<IEnumerable<RuleModel>> GetAll()
        {
            IEnumerable<Rule> Rule = await _RuleRepository.GetAll();
            return Rule.Select(c => _mapper.Map<RuleModel>(c));
        }

        /// <summary>
        ///  Get Rules by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Rules list according to the page.</returns>
        public async Task<IEnumerable<RuleModel>> GetPaginated(int pageSize, int pageIndex)
        {
            IEnumerable<Rule> Rules = await _RuleRepository.GetPaginated(pageSize, pageIndex);
            return Rules.Select(c => _mapper.Map<RuleModel>(c));
        }

        /// <summary>
        /// Get Total Count.
        /// </summary>
        public async Task<int> GetTotalCount()
        {
            return await _RuleRepository.GetTotalCount();
        }

        /// <summary>
        /// Add new Rule.
        /// </summary>
        /// <param name="RuleModel">The Rule model.</param>
        /// <returns>A RuleModel.</returns>
        public async Task<RuleModel> Insert(RuleModel RuleModel)
        {
            Rule Rule = _mapper.Map<Rule>(RuleModel);
            string errors = await _validateRule(Rule, true);

            if (errors != "")
                throw new ValidationException(errors);

            var userResult = await _RuleRepository.Insert(Rule);
            RuleModel.Id = userResult.Id;
            return RuleModel;
        }

        /// <summary>
        /// Update a Rule.
        /// </summary>
        /// <param name="RuleModel">The Rule Model.</param>
        /// <returns>A RuleModel.</returns>
        public async Task<RuleModel> Update(RuleModel RuleModel)
        {
            var RuleEntity = await _RuleRepository.Get(RuleModel.Id);
            string errors = await _validateRule(RuleEntity, false);

            if (errors != "")
                throw new ValidationException(errors);

            _mapper.Map(RuleModel, RuleEntity);
            await _RuleRepository.Update(RuleEntity);
            return RuleModel;
        }

        /// <summary>
        /// Remove a Rule by identifier.
        /// </summary>
        /// <param name="id">Rule identifier</param>
        /// <returns>True if the Rule is delete</returns>
        public async Task<bool> Delete(Guid id)
        {
            var Rule = await _RuleRepository.Get(id);
            if (Rule == null)
                return false;
            await _RuleRepository.Delete(Rule);
            return true;
        }

        #endregion Methods

        #region Private Methods

        /// <summary>
        /// Validate Rule model.
        /// </summary>
        /// <param name="Rule">Rule entity</param>
        /// <param name="isNew">Indicate if Rule is new</param>
        /// <returns>Errors list</returns>
        private async Task<string> _validateRule(Rule Rule, bool isNew)
        {
            List<string> errors = new List<string>();
            if (isNew)
            {
                var RuleEntity = await _RuleRepository.Get(Rule.Id);
                if (RuleEntity is not null)
                    errors.Add("RuleExists");
            }
            else
            {
                var RuleEntity = await _RuleRepository.Get(Rule.Id);
                if (RuleEntity is null)
                    errors.Add("RuleNotExists");
            }

            return errors.Any() ? errors.Aggregate((c, n) => c + "*" + n) : "";
        }

        #endregion
    }
}
