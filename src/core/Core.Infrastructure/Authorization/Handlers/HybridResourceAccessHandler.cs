namespace Core.Infrastructure.Authorization.Handlers;

using Core.Infrastructure.Authorization.Requirements;
using Core.Infrastructure.Authorization.Resolvers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

/// <summary>
/// Handler for HybridResourceAccessRequirement.
/// Logic: (IsBackOffice AND HasPermission) OR (IsAppUser AND IsOwner).
/// </summary>
public class HybridResourceAccessHandler : AuthorizationHandler<HybridResourceAccessRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUserContext _userContext;
    private readonly IResourceOwnerResolver _ownerResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="HybridResourceAccessHandler"/> class.
    /// </summary>
    /// <param name="httpContextAccessor">The HTTP context accessor.</param>
    /// <param name="userContext">The user context service.</param>
    /// <param name="ownerResolver">The resource owner resolver.</param>
    public HybridResourceAccessHandler(
        IHttpContextAccessor httpContextAccessor,
        IUserContext userContext,
        IResourceOwnerResolver ownerResolver)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
        _ownerResolver = ownerResolver ?? throw new ArgumentNullException(nameof(ownerResolver));
    }

    /// <inheritdoc />
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, HybridResourceAccessRequirement requirement)
    {
        // PATH A: BackOffice with Permission
        if (_userContext.IsBackOfficeUser)
        {
            if (_userContext.HasPermission(requirement.Permission))
            {
                context.Succeed(requirement);
                return;
            }
            context.Fail(new AuthorizationFailureReason(this, $"BackOffice user lacks permission: {requirement.Permission}"));
            return;
        }

        // PATH B: AppUser Ownership
        if (_userContext.IsAppUser)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null || !httpContext.Request.RouteValues.TryGetValue(requirement.ResourceIdRouteParameter, out var routeValue) ||
                !Guid.TryParse(routeValue?.ToString(), out var resourceId))
            {
                context.Fail(new AuthorizationFailureReason(this, $"Missing route parameter: {requirement.ResourceIdRouteParameter}"));
                return;
            }

            var ownerId = await _ownerResolver.GetResourceOwnerIdAsync("UserApp", resourceId);

            if (ownerId.HasValue && ownerId.Value == _userContext.UserId)
            {
                context.Succeed(requirement);
                return;
            }

            context.Fail(new AuthorizationFailureReason(this, "App user does not own this resource."));
            return;
        }

        // Unknown user type
        context.Fail(new AuthorizationFailureReason(this, "Unknown user type."));
    }
}