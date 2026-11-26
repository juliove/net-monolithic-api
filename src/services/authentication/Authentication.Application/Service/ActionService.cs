namespace Authentication.Application.Service
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using AutoMapper;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Service class to manage the Action information.
    /// </summary>
    public class ActionService : IActionService
    {
        #region Variables

        private readonly IActionRepository _ActionRepository;
        private readonly IMapper _mapper;

        #endregion

        #region Constructor

        public ActionService(IActionRepository ActionRepository,
                           IMapper mapper
                           )
        {
            _ActionRepository = ActionRepository;
            _mapper = mapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets a Action by id.
        /// </summary>
        /// <param name="id">Action identifier</param>
        /// <returns>Action model</returns>
        public async Task<ActionModel> Get(Guid id)
        {
            var Action = await _ActionRepository.Get(id);
            var ActionModel = _mapper.Map<ActionModel>(Action);
            return ActionModel;
        }

        /// <summary>
        /// Gets all Actions.
        /// </summary>
        /// <returns>IEnumerable Action</returns>
        public async Task<IEnumerable<ActionModel>> GetAll()
        {
            IEnumerable<Action> Action = await _ActionRepository.GetAll();
            return Action.Select(c => _mapper.Map<ActionModel>(c));
        }

        /// <summary>
        /// Get Total Count.
        /// </summary>
        public async Task<int> GetTotalCount()
        {
            return await _ActionRepository.GetTotalCount();
        }

        /// <summary>
        ///  Get Actions by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Actions list according to the page.</returns>
        public async Task<IEnumerable<ActionModel>> GetPaginated(int pageSize, int pageIndex)
        {
            IEnumerable<Action> Actions = await _ActionRepository.GetPaginated(pageSize, pageIndex);
            return Actions.Select(c => _mapper.Map<ActionModel>(c));
        }

        /// <summary>
        /// Add new Action.
        /// </summary>
        /// <param name="ActionModel">The Action model.</param>
        /// <returns>A ActionModel.</returns>
        public async Task<ActionModel> Insert(ActionModel ActionModel)
        {
            Action Action = _mapper.Map<Action>(ActionModel);
            string errors = await _validateAction(Action, true);

            if (errors != "")
                throw new ValidationException(errors);

            var actionResult = await _ActionRepository.Insert(Action);
            ActionModel = _mapper.Map<ActionModel>(actionResult);
            return ActionModel;
        }

        /// <summary>
        /// Update a Action.
        /// </summary>
        /// <param name="ActionModel">The Action Model.</param>
        /// <returns>A ActionModel.</returns>
        public async Task<ActionModel> Update(ActionModel ActionModel)
        {
            var ActionEntity = await _ActionRepository.Get(ActionModel.Id);
            string errors = await _validateAction(ActionEntity, false);

            if (errors != "")
                throw new ValidationException(errors);

            _mapper.Map(ActionModel, ActionEntity);
            await _ActionRepository.Update(ActionEntity);
            return ActionModel;
        }

        /// <summary>
        /// Remove a Action by identifier.
        /// </summary>
        /// <param name="id">Action identifier</param>
        /// <returns>True if the Action is delete</returns>
        public async Task<bool> Delete(Guid id)
        {
            var Action = await _ActionRepository.Get(id);
            if (Action == null)
                return false;
            await _ActionRepository.Delete(Action);
            return true;
        }

        #endregion Methods

        #region Private Methods

        /// <summary>
        /// Validate Action model.
        /// </summary>
        /// <param name="Action">Action entity</param>
        /// <param name="isNew">Indicate if Action is new</param>
        /// <returns>Errors list</returns>
        private async Task<string> _validateAction(Action Action, bool isNew)
        {
            List<string> errors = new List<string>();
            if (isNew)
            {
                var ActionEntity = await _ActionRepository.Get(Action.Id);
                if (ActionEntity is not null)
                    errors.Add("ActionExists");
            }
            else
            {
                var ActionEntity = await _ActionRepository.Get(Action.Id);
                if (ActionEntity is null)
                    errors.Add("ActionNotExists");
            }

            return errors.Any() ? errors.Aggregate((c, n) => c + "*" + n) : "";
        }

        #endregion
    }
}
