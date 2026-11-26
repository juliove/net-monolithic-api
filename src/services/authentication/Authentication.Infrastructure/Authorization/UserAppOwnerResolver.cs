namespace Authentication.Infrastructure.Authorization;

using Core.Infrastructure.Authorization.Resolvers;
using Authentication.Domain.IRepositories;
using System.Threading;

/// <summary>
/// Resolves ownership for UserApp resources (Back Office users).
/// </summary>
public class UserAppOwnerResolver : IResourceOwnerResolver
{
    private readonly IUserAppRepository _userAppRepository;

    public UserAppOwnerResolver(IUserAppRepository userAppRepository)
    {
        _userAppRepository = userAppRepository ?? throw new ArgumentNullException(nameof(userAppRepository));
    }

    public async Task<Guid?> GetResourceOwnerIdAsync(string resourceType, Guid resourceId, CancellationToken cancellationToken = default)
    {
        if (!string.Equals(resourceType, "UserApp", StringComparison.OrdinalIgnoreCase))
            return null;

        var userApp = await _userAppRepository.Get(resourceId);
        return userApp?.PersonId;
    }
}