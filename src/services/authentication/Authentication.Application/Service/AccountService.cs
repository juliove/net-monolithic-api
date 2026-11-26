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
    using System.Collections.Generic;
    using System.Diagnostics;
using System.Net;
using Core.Domain.Constants;

/// <summary>
/// Class AccountService to management back offices users account.
/// </summary>
    public class AccountService : IAccountService
    {
        private readonly SignInManager<UserBO> _signInManager;
        private readonly UserManager<UserBO> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JwtIssuerOptions _jwtOptions;
        private readonly IConfiguration _config;
        private readonly IUserRepository _userRepository;
        private readonly IUserClaimStore<UserBO> _userClaimStore;
        private readonly IMapper _mapper;
        private ISession? _session => _httpContextAccessor.HttpContext?.Session;

        #region Constructor

        public AccountService(IConfiguration config, SignInManager<UserBO> signInManager,
                              UserManager<UserBO> userManager, IHttpContextAccessor httpContextAccessor,
                              IOptions<JwtIssuerOptions> jwtOptions, IUserRepository userRepository,
                              IUserStore<UserBO> userStore,
                              IMapper mapper) : base()
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _jwtOptions = jwtOptions.Value;
            _config = config;
            _userRepository = userRepository;
            _userClaimStore = (IUserClaimStore<UserBO>)userStore;
            _mapper = mapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Validate login credentials.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Account information if the signedUser exist.</returns>
        public async Task<AccountModel> PasswordSignInAsync(SessionModel model)
        {
            var userEntity = await _userRepository.GetLoginByEmailAsync(model.Email);
            if (userEntity is null)
                return new AccountModel();

            string errors = await _validateUser(userEntity);
            if (errors != "")
                throw new ValidationException(errors);

            await _signInManager.SignOutAsync();

            var passwordSignInResult = await _signInManager.PasswordSignInAsync(userEntity, model.Password, isPersistent: model.RememberMe, lockoutOnFailure: false);

            if (passwordSignInResult.Succeeded)
            {
                #region Generación de Claims y Token

                var now = DateTime.UtcNow;
                var dateTimeNowMS = DateTime.UtcNow.ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;

                #region Claims Iniciales

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, userEntity.Id.ToString()),
                    new Claim(ClaimTypes.Email, userEntity.Email!),
                    new Claim(ClaimTypes.Name, userEntity.UserName!),
                    new Claim(ClaimTypes.Actor, userEntity.Person.Name + "\t" + userEntity.Person.LastName),
                    new Claim(CustomClaimTypes.UserType, "BO") // Marca al usuario como Back Office
                };

                // Claim de Rol
                if (userEntity.Role != null)
                {
                    claims.Add(new Claim(ClaimTypes.Role, userEntity.Role.Code));
                }

                #endregion

                #region Permisos Planos (Claims de Autorización)

                var ruleActions = await _userRepository.GetPermissionsByRoleIdAsync(userEntity.RoleId);
                foreach (var ruleAction in ruleActions)
                {
                    if (ruleAction.Rule != null && ruleAction.Action != null)
                    {
                        claims.Add(new Claim(CustomClaimTypes.Permission, $"{ruleAction.Rule.Code}.{ruleAction.Action.Code}"));
                    }
                }

                #endregion

                #region Generación del Token

                await _removeCurrentUserClaim(userEntity, claims);
                await _userManager.AddClaimsAsync(userEntity, claims);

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

                #endregion

                #region Construcción de Respuesta

                UserBOModel userModel = _mapper.Map<UserBO, UserBOModel>(userEntity);

                var roleModel = _mapper.Map<Role, RoleModel>(userEntity.Role!);
                var ruleActionsDto = await _userRepository.GetPermissionsByRoleIdAsync(userEntity.RoleId);
                var ruleActionModels = _mapper.Map<List<RuleAction>, List<RuleActionModel>>(ruleActionsDto);
                roleModel.RuleActions = ruleActionModels;
                var permissions = _buildPermissions(ruleActionModels.OrderBy(ra => ra.Rule!.Order).ToList());
                userModel.RoleName = roleModel.Name;
                //signedUser.RefreshToken = GenerateRefreshToken();
                //var result = _userRepository.Update(signedUser);

                AccountModel accountModel = new AccountModel
                {
                    UserName = userEntity.UserName!,
                    Email = userEntity.Email!,
                    Token = tokenString,
                    RefreshToken = "", //signedUser.RefreshToken,
                    Expiration = now.Add(TimeSpan.FromMinutes(Convert.ToInt16(_config["Tokens_Expiration"]))).ToString(),
                    ExpirationMS = Math.Round(expireTimeMS - dateTimeNowMS),
                    User = userModel,
                    Permissions = permissions
                };

                #endregion

                return accountModel;

                #endregion
            }

            return new AccountModel();
        }


        /// <summary>
        /// Build url endpoint.
        /// </summary>
        /// <param name="userModel">User model</param>
        /// <param name="userName">User name</param>
        /// <returns>Url endpoint to confirm signedUser from email</returns>
        public string buildCallbackurl(UserBOModel userModel, string userName)
        {
            string callbackurl = "";
            var url = _config["QUOCA_URL_BO"];
            var now = DateTime.UtcNow;

            if (userModel == null)
            {
                callbackurl = string.Format("https://{0}/register?email={1}", (url ?? "").ToString(), userName);
            }
            else
            {
                UserBO user = _mapper.Map<UserBOModel, UserBO>(userModel);
                var jwt = new JwtSecurityToken(
                                issuer: _config["Tokens_Issuer"],
                                audience: _config["Tokens_Audience"],
                                notBefore: now,
                                expires: now.Add(TimeSpan.FromMinutes(Convert.ToInt16(_config["Tokens_Expiration"])))
                            );

                var token = new JwtSecurityTokenHandler().WriteToken(jwt);
                callbackurl = string.Format("https://{0}/login?email={1}&token={2}", (url ?? "").ToString(), userModel.Email!, token);
            }
            return callbackurl;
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

            confirmationCode = confirmationCode.Replace(" ", "").Replace("\r", "").Replace("\n", "");

            var encodedToken = WebUtility.UrlEncode(confirmationCode);


            var expirationMinutes = Convert.ToInt16(_config["Token_Expiration_Email"] ?? "5");
            var now = DateTime.UtcNow;


            var jwt = new JwtSecurityToken(
                issuer: _config["Tokens_Issuer"],
                audience: _config["Tokens_Audience"],
                notBefore: now,
                expires: now.AddMinutes(expirationMinutes),
                claims: new List<Claim>
                {
            new Claim("reset_token", encodedToken)
                },
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Tokens_Key"] ?? "")),
                    SecurityAlgorithms.HmacSha256)
            );

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(jwt);
            Debug.WriteLine($"Generated Token: {jwtToken}");

            // Construir la URL utilizando el JWT generado en lugar del token original
            var callbackurl = string.Format("{0}/reset-password?userid={1}&email={2}&token={3}",
                (_config["QUOCA_URL_BO"] ?? "").ToString(), user.Id.ToString(), email, jwtToken);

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
        /// <returns>User if password is reset.Null else</returns>
        public async Task<UserBO?> ResetPassword(ResetPasswordModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());
            Debug.WriteLine($"Received Token: {model.Token}");
            if (user is null)
                return null;

            try
            {
                var handler = new JwtSecurityTokenHandler();
                SecurityToken validatedToken;

                var principal = handler.ValidateToken(model.Token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Tokens_Key"] ?? "")),
                    ValidateIssuer = true,
                    ValidIssuer = _config["Tokens_Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _config["Tokens_Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out validatedToken);

                var jwtToken = validatedToken as JwtSecurityToken;

                var extractedToken = jwtToken?.Claims.FirstOrDefault(c => c.Type == "reset_token")?.Value;
                if (string.IsNullOrEmpty(extractedToken))
                    throw new ValidationException("Invalid reset token");


                extractedToken = WebUtility.UrlDecode(extractedToken);

                var result = await _userManager.ResetPasswordAsync(user, extractedToken, model.NewPassword);
                if (result.Succeeded)
                {
                    return user;
                }
                else
                {
                    throw new ValidationException(result.Errors.Select(c => c.Description)
                        .Aggregate((c, n) => c + "," + n));
                }
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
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
        private async Task<string> _validateUser(UserBO user)
        {
            List<string> errors = new List<string>();

            //if (!IsSignedIn(signedUser))
            //    errors.Add("Verify sesion active");
            if (!user.IsActive)
                errors.Add("User is not active.");
            if (!user.EmailConfirmed)
                errors.Add("The account is not confirmed. Please confirm the account from your email");

            if (errors.Any())
                return errors.Aggregate((c, n) => c + "*" + n);

            return "";
        }

        /// <summary>
        /// Generate password random with the follow requirements:
        /// Total of 8 characters.
        /// Include at least one capital letter.
        /// Includes at least one lowercase letter.
        /// Includes at least one number.
        /// Include a special character.
        /// </summary>
        /// <returns>A new password.</returns>
        private string _generatePasswordRandom()
        {
            string uppercaseLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string lowercaseLetters = "abcdefghijklmnopqrstuvwxyz";
            string specialCharacters = "!@#$%^&*()_+[]{}|;:,.<>?";
            string numbers = "0123456789";

            Random random = new Random();
            char randomUpper = uppercaseLetters[random.Next(uppercaseLetters.Length)];
            char randomLower = lowercaseLetters[random.Next(lowercaseLetters.Length)];
            char randomSpecial = specialCharacters[random.Next(specialCharacters.Length)];
            char randomNumber = numbers[random.Next(numbers.Length)];

            string remainingChars = new string(Enumerable.Repeat(uppercaseLetters + lowercaseLetters + specialCharacters, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            string password = new string(new[] { randomUpper, randomLower, randomNumber, randomSpecial }.Concat(remainingChars).ToArray());
            return password;
        }

        /// <summary>
        /// Remove claims to signed user.
        /// </summary>
        /// <param name="user">User entity</param>
        /// <param name="claims">Claims to remove</param>
        /// <returns>True if the claims will be removed</returns>
        private async Task<bool> _removeCurrentUserClaim(UserBO user, List<Claim> claims)
        {
            await _userClaimStore.RemoveClaimsAsync(user, claims, CancellationToken.None);
            return true;
        }

        /// <summary>
        /// Remove claims to signed user.
        /// </summary>
        /// <param name="user">User entity</param>
        /// <returns>True if the claims will be removed</returns>
        private async Task<bool> _removeCurrentUserClaim(UserBO user)
        {
            var claims = new[] {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email!),
                    new Claim(ClaimTypes.Name, user.UserName!),
                    new Claim(JwtRegisteredClaimNames.Sub, user.Email!),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToUniversalTime().ToString(), ClaimValueTypes.Integer64),
            };
            await _userClaimStore.RemoveClaimsAsync(user, claims, CancellationToken.None);
            return true;
        }

        /// <summary>
        /// Verify if user is 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private bool IsSignedIn(UserBO user)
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

        /// <returns>Date converted to seconds since Unix epoch (Jan 1, 1970, midnight UTC).</returns>
        private static long ToUnixEpochDate(DateTime date)
          => (long)Math.Round((date.ToUniversalTime() - new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero)).TotalSeconds);

        /// <summary>
        /// Builds a hierarchical permissions tree from flat RuleAction models.
        /// </summary>
        private List<PermissionsModel> _buildPermissions(List<RuleActionModel> ruleActionModels)
        {
            var ruleActionsWithRules = ruleActionModels.Where(y => y.Rule is not null).ToList();

            var actionsByCode = ruleActionsWithRules
                .Where(y => y.Action is not null)
                .GroupBy(y => y.Rule!.Code)
                .ToDictionary(g => g.Key, g => g.Select(y => y.Action!).ToList());

            var childrenByParent = ruleActionsWithRules
                .Where(y => y.Rule!.Parent is not null)
                .GroupBy(y => y.Rule!.Parent!)
                .ToDictionary(g => g.Key, g => g
                    .GroupBy(y => y.Rule!.Order)
                    .Select(z => z.First())
                    .ToList());

            var permissionsList = new List<PermissionsModel>();
            var processedCodes = new HashSet<string>();

            foreach (var item in ruleActionsWithRules)
            {
                if (item.Rule!.Level != 0) continue;
                if (!processedCodes.Add(item.Rule.Code)) continue;

                try
                {
                    var permissionsModel = new PermissionsModel
                    {
                        Rule = item.Rule!,
                        Actions = actionsByCode.GetValueOrDefault(item.Rule.Code) ?? new List<ActionModel>(),
                        Childs = new List<PermissionsModel>()
                    };

if (childrenByParent.TryGetValue(item.Rule.Code, out var children))
                        {
                            foreach (var child in children)
                            {
                                if (child.Rule is not null)
                                {
permissionsModel.Childs.Add(new PermissionsModel
                                {
                                    Rule = child.Rule!,
                                    Actions = actionsByCode.GetValueOrDefault(child.Rule.Code) ?? new List<ActionModel>()
                                });
                                }
                            }
                        }

                    permissionsList.Add(permissionsModel);
                }
                catch { }
            }

            return permissionsList;
        }

        /// <summary>
        /// Recursively finds child permissions for a given rule.
        /// </summary>
        private List<PermissionsModel> _findChildsForRule(PermissionsModel node, RuleActionModel ruleAction,
                                                          List<RuleActionModel> ruleActionRoleList)
        {
            node.Childs = new List<PermissionsModel>();
            node.Rule = ruleAction.Rule!;

            node.Actions = ruleActionRoleList.Where(y => y.Rule!.Code == node.Rule!.Code)
                                                    .Where(y => y.Action is not null)
                                                    .Select(y => y.Action!)
                                                    .ToList();

            var childList = ruleActionRoleList.Where(y => y.Rule!.Parent == node.Rule!.Code)
                                           .GroupBy(y => y.Rule!.Code)
                                           .Select(z => z.First()).ToList();

            foreach (var child in childList)
            {
                node.Childs = _findChildsForRule(node, child, ruleActionRoleList);
            }

            return node.Childs;
        }

#endregion
    }
}
