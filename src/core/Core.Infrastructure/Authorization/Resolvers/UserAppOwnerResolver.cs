namespace Core.Infrastructure.Authorization.Resolvers;

/// <summary>
/// Resolves ownership for UserApp resources.
/// </summary>
public class UserAppOwnerResolver : IResourceOwnerResolver
{
    // Implementation moved to Authentication.Infrastructure to avoid circular dependency
    // This file is kept as a placeholder - actual implementation is in Authentication.Infrastructure
    public Task<Guid?> GetResourceOwnerIdAsync(string resourceType, Guid resourceId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Use UserAppOwnerResolver from Authentication.Infrastructure");
    }
}