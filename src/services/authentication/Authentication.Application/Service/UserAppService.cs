namespace Authentication.Application.Service
{
    using System.ComponentModel.DataAnnotations;
    using System.Security.Claims;
    using Authentication.Application.IServices;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// User Service class to manage the mobile user information.
    /// </summary>
    public class UserAppService : IUserAppService
    {
        #region Variables

        private readonly IUserAppRepository _userRepository;
        private readonly IPersonRepository _personRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPasswordHasher<UserApp> _hashingService;
        private readonly UserManager<UserApp> _userManager;
        private readonly IMapper _mapper;

        #endregion

        #region Constructor

        public UserAppService(
            IUserAppRepository userRepository,
            IPersonRepository personRepository,
            IHttpContextAccessor httpContextAccessor,
            IPasswordHasher<UserApp> hashingService,
            UserManager<UserApp> userManager,
            IMapper mapper
            )
        {
            _userRepository = userRepository;
            _personRepository = personRepository;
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
        /// <param name="id">User identifier.</param>
        /// <returns>User model.</returns>
        public async Task<UserAppModel> Get(Guid id)
        {
            var user = await _userRepository.Get(id);
            var userModel = _mapper.Map<UserAppModel>(user);
            return userModel;
        }

        /// <summary>
        /// Gets all countries.
        /// </summary>
        /// <returns>IEnumerable User.</returns>
        public async Task<IEnumerable<UserAppModel>> GetAll()
        {
            IEnumerable<UserApp> User = await _userRepository.GetAll();
            return User.Select(c => _mapper.Map<UserAppModel>(c));
        }

        /// <summary>
        /// Get Total Count.
        /// </summary>
        public async Task<int> GetTotalCount()
        {
            return await _userRepository.GetTotalCount();
        }

        /// <summary>
        /// Add new user.
        /// </summary>
        /// <param name="userModel">The User model.</param>
        /// <returns>Generated identifier user.</returns>
        public async Task<UserAppModel> Insert(UserAppModel userModel)
        {
            UserApp user = _mapper.Map<UserApp>(userModel);
            _fillIdentityParameters(ref user);
            string errors = await _validateUser(user, true);

            if (errors != "")
                throw new ValidationException(errors);

            var person = await _ValidatePerson(user);
            if (person is not null)
            {
                user.Person = person;
                user.Person.CreatedBy = userModel.Email;
                user.Person.CreatedAt = DateTime.UtcNow;
            }
            user.CreatedBy = userModel.Email;
            user.CreatedAt = DateTime.UtcNow;
            var userResult = await _userRepository.Insert(user);
            userModel.Id = userResult.Id;
            return userModel;
        }

        /// <summary>
        /// Update a User.
        /// </summary>
        /// <param name="userModel">The User Model.</param>
        /// <returns>Not return</returns>
        public async Task<UserAppModel> Update(UserAppModel userModel)
        {
            var userEntity = await _userRepository.Get(userModel.Id);
            string errors = await _validateUser(userEntity, false);

            if (errors != "")
                throw new ValidationException(errors);

            _mapper.Map(userModel, userEntity);

            await _userRepository.Update(userEntity);
            return userModel;
        }

        /// <summary>
        /// Get users by page.
        /// </summary>
        /// <param name="pageSize">The page size.</param>
        /// <param name="pageIndex">The page index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>IEnumerable User list</returns>
        public async Task<IEnumerable<UserAppModel>> GetAllPaginated(int pageSize, int pageIndex, string filter, string personId, string companyId)
        {
            IEnumerable<UserApp> users = await _userRepository.GetPaginated(pageSize, pageIndex, filter, personId, companyId);
            return users.Select(c => _mapper.Map<UserAppModel>(c));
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
        public async Task<UserAppModel> GetCurrentUserEntity()
        {
            IEnumerable<Claim> CurrentUserClaims = _httpContextAccessor.HttpContext!.User.Claims;

            var user = new UserApp();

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
            return _mapper.Map<UserAppModel>(user);
        }

        #endregion Methods

        #region Private Methods

        /// <summary>
        /// Fill others parameters to user entity.
        /// </summary>
        /// <param name="user">User entity</param>
        /// <param name="status">True to Back Office. False to App mobile</param>
        private void _fillIdentityParameters(ref UserApp user)
        {
            user.PasswordHash = _hashingService.HashPassword(user, "Abcd1234*");
            user.NormalizedEmail = user.Email!.ToUpper();
            user.NormalizedUserName = user.UserName!.ToUpper();
            user.EmailConfirmed = true; //this value will be false when the user confirm the email by inbox.
            user.IsActive = true;
            user.ConcurrencyStamp = Guid.NewGuid().ToString("D");
            user.SecurityStamp = Guid.NewGuid().ToString("D");
        }

        private async Task<Person> _ValidatePerson(UserApp user)
        {
            Person? person = await _personRepository.GetByBiometricId(user.Person!.BiometricId!);
            if (person is not null)
                return person;
            return user.Person!;
        }

        /// <summary>
        /// Valdate user model.
        /// </summary>
        /// <param name="user">User entity</param>
        /// <param name="isNew">Indicate if user is new</param>
        /// <returns>Errors list</returns>
        private async Task<string> _validateUser(UserApp user, bool isNew)
        {
            List<string> errors = new List<string>();
            if (isNew)
            {
                bool userName = await _userRepository.GetByUserName(user.UserName!);
                if (userName)
                    errors.Add("UserNameExists");
                bool emailExist = await _userRepository.GetByEmail(user.Email!);
                if (emailExist)
                    errors.Add("EmailExists");
            }
            if (user == null)
            {
                errors.Add("UserNotExists");
            }
            if (errors.Any())
                return errors.Aggregate((c, n) => c + "*" + n);

            return "";
        }

        #endregion
    }
}
