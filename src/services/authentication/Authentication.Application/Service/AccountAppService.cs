namespace Authentication.Application.Service
{
    using Microsoft.AspNetCore.Identity;
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Options;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Authentication.Application.IServices;
    using System.ComponentModel.DataAnnotations;
    using System.Security.Claims;
    using Microsoft.IdentityModel.Tokens;
    using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Core.Domain.Constants;

/// <summary>
/// Class AccountService all login ModelBusiness.
/// </summary>
    public class AccountAppService : IAccountAppService
    {
        private readonly SignInManager<UserApp> _signInManager;
        private readonly UserManager<UserApp> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JwtIssuerOptions _jwtOptions;
        private readonly IConfiguration _config;
        private readonly IUserAppRepository _userRepository;
        private readonly IUserClaimAppRepository _userClaimAppRepository;
        private readonly IMapper _mapper;

        #region Constructor

        public AccountAppService(IConfiguration config, SignInManager<UserApp> signInManager,
                              UserManager<UserApp> userManager, IHttpContextAccessor httpContextAccessor,
                              IOptions<JwtIssuerOptions> jwtOptions, IUserAppRepository userRepository,
                              IUserClaimAppRepository userClaimAppRepository,
                              IMapper mapper) : base()
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _jwtOptions = jwtOptions.Value;
            _config = config;
            _userRepository = userRepository;
            _userClaimAppRepository = userClaimAppRepository;
            _mapper = mapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Validate login credential.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Account information if the signedUser exist.</returns>
        public async Task<AccountAppModel> PasswordSignInAsync(SessionModel model)
        {
            var userEntity = await _userRepository.GetLoginByEmailAsync(model.Email);
            if (userEntity is null)
                return new AccountAppModel();
            await _signInManager.SignOutAsync();

            string errors = await _validateUser(userEntity);
            if (errors != "")
                throw new ValidationException(errors);

            var passwordSignInResult = await _signInManager.PasswordSignInAsync(userEntity, model.Password, isPersistent: model.RememberMe, lockoutOnFailure: false);

            if (passwordSignInResult.Succeeded)
            {
                var now = DateTime.UtcNow;
                var dateTimeNowMS = DateTime.UtcNow.ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;

                var userClaims = new List<UserClaim>
                {
                    new UserClaim(ClaimTypes.NameIdentifier, userEntity.Id.ToString()),
                    new UserClaim(ClaimTypes.Email, userEntity.Email!),
                    new UserClaim(ClaimTypes.Name, userEntity.UserName!),
                    new UserClaim(ClaimTypes.Actor, userEntity.Person!.Name+"\t"+userEntity.Person.LastName),
                    new UserClaim(CustomClaimTypes.UserType, "APP") // Indicate App user
                };

                await _removeCurrentUserClaim(userEntity);
                await _userClaimAppRepository.AddClaimsAsync(userEntity, userClaims);

                var claims = userClaims.Select(uc => uc.ToClaim()).ToList();

                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Tokens_Key"] ?? ""));
                var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

                var expireTimeMS = now.Add(TimeSpan.FromMinutes(Convert.ToInt16(_config["Tokens_Expiration"])))
                                      .ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;

                var jwt = new JwtSecurityToken(
                    issuer: _config["Tokens_Issuer"],
                    audience: _config["Tokens_Audience"],
                    claims: claims,
                    notBefore: now,
                    expires: now.Add(TimeSpan.FromMinutes(Convert.ToInt16(_config["Tokens_Expiration"]))),
                    signingCredentials: signinCredentials
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(jwt);

                UserAppModel userModel = _mapper.Map<UserApp, UserAppModel>(userEntity);

                //var roleEntity = roleRepository.Get(signedUser.RoleId);

                //var roleModel = _mapper.Map<Role, RoleModel>(roleEntity);
                //userModel.Permissions = _buildPermissions(roleModel.AuthorizationRuleActionRoles.ToList());

                //signedUser.RefreshToken = GenerateRefreshToken();
                //var result = _userRepository.Update(signedUser);

                AccountAppModel accountModel = new AccountAppModel
                {
                    UserName = userEntity.UserName!,
                    Email = userEntity.Email!,
                    Token = tokenString,
                    RefreshToken = "", //signedUser.RefreshToken,
                    Expiration = now.Add(TimeSpan.FromMinutes(Convert.ToInt16(_config["Tokens_Expiration"]))).ToString(),
                    ExpirationMS = Math.Round(expireTimeMS - dateTimeNowMS),
                    User = userModel
                };
                return accountModel;
            }
            else return new AccountAppModel();
        }


        /// <summary>
        /// Build url endpoint.
        /// </summary>
        /// <param name="userModel">User model</param>
        /// <param name="userName">User name</param>
        /// <returns>Url endpoint to confirm signedUser from email</returns>
        public string buildCallbackurl(UserAppModel userModel, string userName)
        {
            string callBackUrl = "";
            var url = _config["MyGallery_BaseURL"];
            var now = DateTime.UtcNow;

            if (userModel == null)
            {
                callBackUrl = string.Format("https://{0}/register?email={1}", (url ?? "").ToString(), userName);
            }
            else
            {
                UserApp user = _mapper.Map<UserAppModel, UserApp>(userModel);
                var jwt = new JwtSecurityToken(
                                issuer: _config["Tokens_Issuer"],
                                audience: _config["Tokens_Audience"],
                                notBefore: now,
                                expires: now.Add(TimeSpan.FromMinutes(Convert.ToInt16(_config["Tokens_Expiration"])))
                            );

                var token = new JwtSecurityTokenHandler().WriteToken(jwt);
                callBackUrl = string.Format("https://{0}/login?email={1}&token={2}", (url ?? "").ToString(), userModel.Email!, token);
            }
            return callBackUrl;
        }

        /// <summary>
        /// Build a url to recovery password.
        /// </summary>
        /// <param name="email">User email.</param>
        /// <returns>A url.</returns>
        public async Task<string> GeneratePasswordResetToken(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return string.Empty;

            var confirmationCode = await _userManager.GeneratePasswordResetTokenAsync(user);
            var callbackurl = string.Format("https://{0}/reset-password?userid={1}&email={2}&token={3}", (_config["QUOCA_URL_MOBILE"] ?? "").ToString(), user.Id.ToString(), email, confirmationCode);
            return callbackurl;
        }

        /// <summary>
        /// Confirm signedUser email.
        /// </summary>
        /// <param name="UserConfirmModel">Model to confirm signedUser</param>
        /// <returns>True if Success. False in case of exception</returns>
        public async Task<bool> ConfirmEmail(UserConfirmModel UserConfirmModel)
        {
            var user = await _userManager.FindByIdAsync(UserConfirmModel.UserId.ToString());
            if (user is null)
                return false;

            var result = await _userManager.ConfirmEmailAsync(user, UserConfirmModel.Token);
            if (result.Succeeded)
            {
                return true;
            }
            else throw new ValidationException(result.Errors.Select(c => c.Description).Aggregate((c, n) => c + "," + n));
        }

        /// <summary>
        /// Change signedUser password.
        /// </summary>
        /// <param name="ChangePasswordModel"></param>
        /// <returns>True if password was chaged. False in exception case</returns>
        public async Task<bool> ChangePassword(ChangePasswordModel ChangePasswordModel)
        {
            var user = await _userManager.FindByIdAsync(ChangePasswordModel.UserId.ToString());
            if (user is null)
                return false;

            var result = await _userManager.ChangePasswordAsync(user, ChangePasswordModel.CurrentPassword, ChangePasswordModel.NewPassword);
            if (result.Succeeded)
            {
                return true;
            }
            else throw new ValidationException(result.Errors.Select(c => c.Description).Aggregate((c, n) => c + "," + n));
        }

        /// <summary>
        /// Reset Password.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>True if password is reseted. False if signedUser is null</returns>
        public async Task<bool> ResetPassword(ResetPasswordModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());
            if (user is null)
                return false;

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                return true;
            }
            else throw new ValidationException(result.Errors.Select(c => c.Description).Aggregate((c, n) => c + "," + n));
        }

        /// <summary>
        /// Close a signedUser session.
        /// </summary>
        /// <param name="id">User identifier</param>
        /// <returns>True isf session is closed</returns>
        public async Task<bool> Logout(Guid id)
        {
            var user = _userManager.FindByIdAsync(id.ToString()).Result;
            if (user is null)
                return false;

            await _removeCurrentUserClaim(user);
            await _signInManager.SignOutAsync();
            return true;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Validate information to user.
        /// </summary>
        /// <param name="user">User entity</param>
        /// <returns>Errors list</returns>
        private async Task<string> _validateUser(UserApp user)
        {
            List<string> errors = new List<string>();

            //if (!IsSignedIn(signedUser))
            //    errors.Add("Verify session active");
            if (!user.IsActive)
                errors.Add("UserNotActive");
            if (!user.EmailConfirmed)
                errors.Add("EmailNotConfirmed");

            if (errors.Any())
                return errors.Aggregate((c, n) => c + "*" + n);

            return "";
        }

        /// <summary>
        /// Remove claims to signed user.
        /// </summary>
        /// <param name="User">User entity.</param>
        /// <returns>True if the claims will be removed.</returns>
        private async Task<bool> _removeCurrentUserClaim(UserApp user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Actor, user.Person!.Name + "\t" + user.Person.LastName),
                new Claim(JwtRegisteredClaimNames.Sub, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToUniversalTime().ToString(), ClaimValueTypes.Integer64),
            };
            await _userClaimAppRepository.RemoveClaimsAsync(user, claims);
            return true;
        }

        /// <summary>
        /// Verify if user is signed in.
        /// </summary>
        /// <param name="user">User entity.</param>
        /// <returns>True if user is signed in.</returns>
        private bool IsSignedIn(UserApp user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email!),
            };
            var userIdentity = new ClaimsIdentity(claims, "cookie");
            ClaimsPrincipal principal = new ClaimsPrincipal(userIdentity);
            return _signInManager.IsSignedIn(principal);
        }

        #endregion
    }
}
