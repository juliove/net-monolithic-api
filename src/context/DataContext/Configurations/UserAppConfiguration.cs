namespace DataContext.Configurations
{
    using Authentication.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Configures the <see cref="UserApp"/> entity, ignoring unused Identity properties and defining the <see cref="UserClaim"/> relationship.
    /// </summary>
    public class UserAppConfiguration : IEntityTypeConfiguration<UserApp>
    {
        /// <summary>
        /// Configures the entity properties and relationships.
        /// </summary>
        /// <param name="builder">The entity type builder used to configure the entity.</param>
        public void Configure(EntityTypeBuilder<UserApp> builder)
        {
            builder.Ignore(c => c.PhoneNumber);
            builder.Ignore(c => c.PhoneNumberConfirmed);
            builder.Ignore(c => c.TwoFactorEnabled);
            builder.Ignore(c => c.LockoutEnd);
            builder.Ignore(c => c.LockoutEnabled);
            builder.Ignore(c => c.AccessFailedCount);
            builder.HasMany(t => t.UserAppClaims)
                   .WithOne(k => k.User)
                   .HasForeignKey("UserId")
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
