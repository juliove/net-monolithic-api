namespace Core.Infrastructure.Authorization.Resolvers;

/// <summary>
/// Resolves the owner ID of a resource given its type and ID.
/// Implementations query the database to find the Owner UserAppId.
/// </summary>
public interface IResourceOwnerResolver
{
    /// <summary>
    /// Gets the Owner UserAppId for a specific resource.
    /// </summary>
    /// <param name="resourceType">Logical resource type (e.g., "UserApp", "Appointment").</param>
    /// <param name="resourceId">The resource unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The Owner UserAppId (Guid) if found; otherwise null.</returns>
    Task<Guid?> GetResourceOwnerIdAsync(string resourceType, Guid resourceId, CancellationToken cancellationToken = default);
}