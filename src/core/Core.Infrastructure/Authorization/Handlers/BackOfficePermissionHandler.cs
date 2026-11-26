namespace Core.Infrastructure.Authorization.Handlers;

using Core.Infrastructure.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Handler for BackOfficePermissionRequirement.
/// Validates: User is BackOffice (user_type=BO) AND has specific permission claim.
/// </summary>
public class BackOfficePermissionHandler : AuthorizationHandler<BackOfficePermissionRequirement>
{
    private readonly IUserContext _userContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="BackOfficePermissionHandler"/> class.
    /// </summary>
    /// <param name="userContext">The user context service.</param>
    public BackOfficePermissionHandler(IUserContext userContext)
    {
        _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
    }

    /// <inheritdoc />
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, BackOfficePermissionRequirement requirement)
    {
        // 1. Must be BackOffice User
        if (!_userContext.IsBackOfficeUser)
        {
            context.Fail(new AuthorizationFailureReason(this, "User is not a Back Office user."));
            return Task.CompletedTask;
        }

        // 2. Must have permission claim
        if (_userContext.HasPermission(requirement.Permission))
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"Missing required permission: {requirement.Permission}"));
        }

        return Task.CompletedTask;
    }
}