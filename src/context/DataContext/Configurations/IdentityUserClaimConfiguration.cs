namespace DataContext.Configurations
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Configures the <see cref="IdentityUserClaim{Guid}"/> entity mapping to the <c>UserClaimBO</c> table.
    /// </summary>
    public class IdentityUserClaimConfiguration : IEntityTypeConfiguration<IdentityUserClaim<System.Guid>>
    {
        /// <summary>
        /// Configures the entity properties and relationships.
        /// </summary>
        /// <param name="builder">The entity type builder used to configure the entity.</param>
        public void Configure(EntityTypeBuilder<IdentityUserClaim<System.Guid>> builder)
        {
            builder.ToTable("UserClaimBO");
        }
    }
}
