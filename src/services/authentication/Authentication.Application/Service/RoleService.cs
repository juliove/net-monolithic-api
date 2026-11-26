namespace Authentication.Application.Service
{
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using AutoMapper;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Service class to manage the role information.
    /// </summary>
    public class RoleService : IRoleService
    {
        #region Variables

        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        #endregion

        #region Constructor

        public RoleService(IRoleRepository roleRepository,
                           IMapper mapper
                           )
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets a Role by id.
        /// </summary>
        /// <param name="id">Role identifier</param>
        /// <returns>Role model</returns>
        public async Task<RoleModel> Get(Guid id)
        {
            var role = await _roleRepository.Get(id);
            var roleModel = _mapper.Map<RoleModel>(role);
            return roleModel;
        }

        /// <summary>
        /// Gets all roles.
        /// </summary>
        /// <returns>IEnumerable Role</returns>
        public async Task<IEnumerable<RoleModel>> GetAll()
        {
            IEnumerable<Role> role = await _roleRepository.GetAll();
            return role.Select(c => _mapper.Map<RoleModel>(c));
        }

        /// <summary>
        /// Get Total Count.
        /// </summary>
        public async Task<int> GetTotalCount()
        {
            return await _roleRepository.GetTotalCount();
        }

        /// <summary>
        ///  Get roles by pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Roles list according to the page.</returns>
        public async Task<IEnumerable<RoleModel>> GetPaginated(int pageSize, int pageIndex, string filter, bool? isActive = null)
        {
            IEnumerable<Role> roles = await _roleRepository.GetPaginated(pageSize, pageIndex, filter, isActive);
            return roles.Select(c => _mapper.Map<RoleModel>(c));
        }

        /// <summary>
        /// Add new role.
        /// </summary>
        /// <param name="roleModel">The Role model.</param>
        /// <returns>A RoleModel.</returns>
        public async Task<RoleModel> Insert(RoleModel roleModel)
        {
            foreach (var item in roleModel.RuleActions!)
            {
                item.Rule = null;
                item.Action = null;
            }

            Role role = _mapper.Map<Role>(roleModel);
            string errors = await _validateRole(role, true);

            if (errors != "")
                throw new ValidationException(errors);

            var userResult = await _roleRepository.Insert(role);
            roleModel.Id = userResult.Id;
            return roleModel;
        }

        /// <summary>
        /// Update a Role.
        /// </summary>
        /// <param name="roleModel">The Role Model.</param>
        /// <returns>A RoleModel.</returns>
        public async Task<RoleModel> Update(RoleModel roleModel)
        {
            foreach (var item in roleModel.RuleActions!)
            {
                item.Rule = null;
                item.Action = null;
            }

            var roleEntity = await _roleRepository.Get(roleModel.Id);
            _mapper.Map(roleModel, roleEntity);

            string errors = await _validateRole(roleEntity, false, false);

            if (errors != "")
                throw new ValidationException(errors);

            await _roleRepository.Update(roleEntity);
            return roleModel;
        }

        /// <summary>
        /// Remove a role by identifier.
        /// </summary>
        /// <param name="id">Role identifier</param>
        /// <returns>True if the role is delete</returns>
        public async Task<bool> Delete(Guid id)
        {
            var role = await _roleRepository.Get(id);
            if (role == null)
                return false;
            var errors = await _validateRole(role, false, true);

            if (!string.IsNullOrEmpty(errors))
            {
                throw new ValidationException(errors);
            }

            await _roleRepository.Delete(role);
            return true;
        }

        #endregion Methods

        #region Private Methods

        /// <summary>
        /// Validate role model.
        /// </summary>
        /// <param name="role">Role entity</param>
        /// <param name="isNew">Indicate if role is new</param>
        /// <returns>Errors list</returns>
        private async Task<string> _validateRole(Role role, bool isNew, bool isDelete = false)
        {
            List<string> errors = new List<string>();

            if (isDelete)
            {
                var roleEntity = await _roleRepository.Get(role.Id);
                if (roleEntity is null)
                    errors.Add("RoleNotExists");

                if (isDelete == true)
                {
                    if (roleEntity?.Users?.Count > 0)
                    {
                        errors.Add("RoleInUse");
                    }
                }
            }
            else
            {
                var roleEntity = await _roleRepository.GetByRoleName(role.Name!);
                var roleEntityByCode = await _roleRepository.GetByRoleCode(role.Code);
                if (isNew)
                {
                    if (roleEntity is not null)
                        errors.Add("NameExists");
                    if (roleEntityByCode is not null)
                        errors.Add("CodeExists");
                }
                else
                {
                    if (roleEntity is not null && roleEntity.Id != role.Id)
                        errors.Add("NameExists");
                    if (roleEntityByCode is not null && roleEntityByCode.Id != role.Id)
                        errors.Add("CodeExists");
                }
            }

            return errors.Any() ? errors.Aggregate((c, n) => c + "*" + n) : "";
        }

        #endregion
    }
}