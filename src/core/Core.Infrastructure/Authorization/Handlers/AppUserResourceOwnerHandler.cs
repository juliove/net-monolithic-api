namespace Core.Infrastructure.Authorization.Handlers;

using Core.Infrastructure.Authorization.Requirements;
using Core.Infrastructure.Authorization.Resolvers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

/// <summary>
/// Handler for AppUserResourceOwnershipRequirement.
/// Validates: User is AppUser (user_type=APP) AND owns the requested resource ID.
/// </summary>
public class AppUserResourceOwnerHandler : AuthorizationHandler<AppUserResourceOwnershipRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUserContext _userContext;
    private readonly IResourceOwnerResolver _ownerResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppUserResourceOwnerHandler"/> class.
    /// </summary>
    /// <param name="httpContextAccessor">The HTTP context accessor.</param>
    /// <param name="userContext">The user context service.</param>
    /// <param name="ownerResolver">The resource owner resolver.</param>
    public AppUserResourceOwnerHandler(
        IHttpContextAccessor httpContextAccessor,
        IUserContext userContext,
        IResourceOwnerResolver ownerResolver)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
        _ownerResolver = ownerResolver ?? throw new ArgumentNullException(nameof(ownerResolver));
    }

    /// <inheritdoc />
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, AppUserResourceOwnershipRequirement requirement)
    {
        // 1. Must be App User
        if (!_userContext.IsAppUser)
        {
            context.Fail(new AuthorizationFailureReason(this, "User is not an App user."));
            return;
        }

        // 2. Extract ResourceId from Route
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null || !httpContext.Request.RouteValues.TryGetValue(requirement.ResourceIdRouteParameter, out var routeValue) ||
            !Guid.TryParse(routeValue?.ToString(), out var resourceId))
        {
            context.Fail(new AuthorizationFailureReason(this, $"Missing or invalid route parameter: {requirement.ResourceIdRouteParameter}"));
            return;
        }

        // 3. Resolve Owner
        var ownerId = await _ownerResolver.GetResourceOwnerIdAsync("UserApp", resourceId);

        if (ownerId.HasValue && ownerId.Value == _userContext.UserId)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, "Access denied: You do not own this resource."));
        }
    }
}