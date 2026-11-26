
namespace Core.Infrastructure.Authorization
{
    using Microsoft.AspNetCore.Authorization;
    using System.Threading.Tasks;

    /// <summary>
    /// Handles <see cref="PermissionRequirement"/> by checking if the user has the required permission.
    /// </summary>
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IUserContext _userContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionHandler"/> class.
        /// </summary>
        /// <param name="userContext">The user context service.</param>
        public PermissionHandler(IUserContext userContext)
        {
            _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
        }

        /// <inheritdoc/>
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            // Only Back Office users have granular permissions. If not BO, fail.
            if (!_userContext.IsBackOfficeUser)
            {
                context.Fail();
                return Task.CompletedTask;
            }

            // Check if the BO user has the required permission
            if (_userContext.HasPermission(requirement.Permission))
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }

            return Task.CompletedTask;
        }
    }
}
