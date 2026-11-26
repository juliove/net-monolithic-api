namespace Authentication.Application.Service
{
    using Authentication.Application.Helper;
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Authentication.Domain.Enums;
    using Authentication.Domain.IRepositories;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Security.Claims;

    /// <summary>
    /// User Service class to manage the user information.
    /// </summary>
    public class UserService : IUserService
    {
        #region Variables

        private readonly IUserRepository _userRepository;
        private readonly IPersonRepository _personRepository;
        //private readonly IRoleRepository _roleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPasswordHasher<UserBO> _hashingService;
        private readonly UserManager<UserBO> _userManager;
        private readonly IMapper _mapper;

        #endregion

        #region Constructor

        public UserService(
            IUserRepository userRepository,
            IPersonRepository personRepository,
            //IRoleRepository roleRepository,
            IHttpContextAccessor httpContextAccessor,
            IPasswordHasher<UserBO> hashingService,
            UserManager<UserBO> userManager,
            IMapper mapper
            )
        {
            _userRepository = userRepository;
            _personRepository = personRepository;
            //_roleRepository = roleRepository;
            _httpContextAccessor = httpContextAccessor;
            _hashingService = hashingService;
            _userManager = userManager;
            _mapper = mapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets a User by id.
        /// </summary>
        /// <param name="id">User identifier</param>
        /// <returns>User model</returns>
        public async Task<UserBOModel> Get(Guid id)
        {
            var user = await _userRepository.Get(id);
            var userModel = _mapper.Map<UserBOModel>(user);
            return userModel;
        }

        /// <summary>
        /// Get Total Count.
        /// </summary>
        public async Task<int> GetTotalCount()
        {
            return await _userRepository.GetTotalCount();
        }

        /// <summary>
        /// Gets all users.
        /// </summary>
        /// <returns>IEnumerable User</returns>
        public async Task<IEnumerable<UserBOModel>> GetAll()
        {
            IEnumerable<UserBO> user = await _userRepository.GetAll();
            return user.Select(c => _mapper.Map<UserBOModel>(c));
        }

        /// <summary>
        /// Add new user.
        /// </summary>
        /// <param name="userModel">The User model.</param>
        /// <returns>Generated identifier user</returns>
        public async Task<UserBOModel> Insert(UserBOModel userModel)
        {
            UserBO user = _mapper.Map<UserBO>(userModel);
            string randomPassword = _fillIdentityParameters(ref user);
            string errors = await _validateUser(user, true);

            if (errors != "")
                throw new ValidationException(errors);

            user.Person = await _validatePerson(user);
            user.Role = null;
            var userResult = await _userRepository.Insert(user);
            userModel.PersonModel = _mapper.Map<PersonModel>(userResult.Person);
            userModel.Id = userResult.Id;
            userModel.Password = randomPassword;
            return userModel;
        }

        /// <summary>
        /// Update a User.
        /// </summary>
        /// <param name="userModel">The User Model.</param>
        /// <returns>Not return</returns>
        public async Task<UserBOModel> Update(UserBOModel userModel)
        {
            var userEntity = await _userRepository.Get(userModel.Id);
            _mapper.Map(userModel, userEntity);
            string errors = await _validateUser(userEntity, false);

            if (errors != "")
                throw new ValidationException(errors);

            _mapper.Map(userModel, userEntity);

            await _userRepository.Update(userEntity);
            return userModel;
        }

        /// <summary>
        ///  Get users by page.
        /// </summary>
        /// <param name="pageSize">The page size.</param>
        /// <param name="pageIndex">The page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <param name="role">The user role.</param>
        /// <param name="status">The user status.</param>
        /// <returns>IEnumerable User list.</returns>
        public async Task<IEnumerable<UserBOModel>> GetAllPaginated(int pageSize, int pageIndex,
                                                                    string filter, string role, string status, string personId)
        {
            string statusIndex = status;
            if (!string.IsNullOrEmpty(status))
            {
                var valuesList = (StatusEnum[])Enum.GetValues(typeof(StatusEnum));
                StatusEnum value = (StatusEnum)Enum.Parse(typeof(StatusEnum), status.ToLower());
                statusIndex = Array.IndexOf(valuesList, value).ToString();
            }

            IEnumerable<UserBO> users = await _userRepository.GetPaginated(pageSize, pageIndex,
                                                                           filter, role, statusIndex, personId);
            return users.Select(c => _mapper.Map<UserBOModel>(c));
        }

        /// <summary>
        /// Remove a user by identifier.
        /// </summary>
        /// <param name="id">User identifier</param>
        /// <returns>True if the user is delete</returns>
        public async Task<bool> Delete(Guid id)
        {
            var user = await _userRepository.Get(id);
            if (user == null)
                return false;
            await _userRepository.Delete(user);
            return true;
        }

        /// <summary>
        /// Get current user.
        /// </summary>
        /// <returns>User entity</returns>
        public async Task<UserBOModel> GetCurrentUserEntity()
        {
            IEnumerable<Claim> CurrentUserClaims = _httpContextAccessor.HttpContext!.User.Claims;

            var user = new UserBO();

            var claimEmail = CurrentUserClaims.FirstOrDefault(c => c.Type == ClaimTypes.Email);

            if (claimEmail != null)
            {
                user = await _userManager.FindByEmailAsync(claimEmail.Value);

                if (user == null)
                {
                    var claimId = CurrentUserClaims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                    user = await _userManager.FindByIdAsync(claimId!.Value);
                }
            }
            else
            {
                var claimId = CurrentUserClaims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                user = await _userManager.FindByIdAsync(claimId!.Value);
            }
            return _mapper.Map<UserBOModel>(user);
        }

        /// <summary>
        /// Gets a User by email.
        /// </summary>
        /// <param name="email">Email identifier</param>
        /// <returns>User model</returns>
        public async Task<UserBOModel> GetByEmail(string email)
        {
            var user = await _userRepository.GetByEmail(email);
            var userModel = _mapper.Map<UserBOModel>(user);
            return userModel;
        }

        #endregion Methods

        #region Private Methods

        /// <summary>
        /// Fill others parameters to user entity.
        /// </summary>
        /// <param name="user">User entity</param>
        private string _fillIdentityParameters(ref UserBO user)
        {
            string password = ServiceHelper.GeneratePasswordRandom();
            user.PasswordHash = _hashingService.HashPassword(user, password);
            user.NormalizedEmail = user.Email!.ToUpper();
            user.UserName = user.Email;
            user.NormalizedUserName = user.UserName.ToUpper();
            user.EmailConfirmed = true;
            user.IsActive = true;
            user.ConcurrencyStamp = Guid.NewGuid().ToString("D");
            user.SecurityStamp = Guid.NewGuid().ToString("D");

            return password;
        }

        /// <summary>
        /// Validate if the person to be inserted already exist.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private async Task<Person> _validatePerson(UserBO user)
        {
            if (user.Person.BiometricId is not null)
            {
                Person? person = await _personRepository.GetByBiometricId(user.Person.BiometricId);
                if (person is not null)
                    return person;
                else
                    return user.Person;
            }
            return user.Person;
        }

        /// <summary>
        /// Validate user model.
        /// </summary>
        /// <param name="user">User entity</param>
        /// <param name="isNew">Indicate if user is new</param>
        /// <returns>Errors list</returns>
        private async Task<string> _validateUser(UserBO user, bool isNew)
        {
            List<string> errors = new List<string>();
            var userName = await _userRepository.GetByUserName(user.UserName!);
            var userEmail = await _userRepository.GetByEmail(user.Email!);

            if (isNew)
            {
                if (userName)
                    errors.Add("UserNameExists");
                if (userEmail != null)
                    errors.Add("EmailExists");
                var userCreatedExist = await _userRepository.GetByEmail(user.CreatedBy);
                if (userCreatedExist == null)
                    errors.Add("CreatorNotExists");
            }

            else
            {
                if (userEmail != null && userEmail.Id != user.Id)
                    errors.Add("EmailExists");
            }

            if (user == null)
            {
                errors.Add("UserNotExists");
            }

            return errors.Any() ? errors.Aggregate((c, n) => c + "*" + n) : "";
        }

        #endregion
    }
}
