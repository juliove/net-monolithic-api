namespace DataContext.Configurations
{
    using Authentication.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Configures the <see cref="Setting"/> entity property max lengths.
    /// </summary>
    public class SettingConfiguration : IEntityTypeConfiguration<Setting>
    {
        /// <summary>
        /// Configures the entity properties and relationships.
        /// </summary>
        /// <param name="builder">The entity type builder used to configure the entity.</param>
        public void Configure(EntityTypeBuilder<Setting> builder)
        {
            builder.Property(e => e.AddressEmailServer).HasMaxLength(50);
            builder.Property(e => e.PasswordEmailServer).HasMaxLength(50);
            builder.Property(e => e.PortEmailServer).HasMaxLength(4);
        }
    }
}
