namespace DataContext.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Action = Authentication.Domain.Entities.Action;

    /// <summary>
    /// Configures the <see cref="Action"/> entity properties and unique indexes.
    /// </summary>
    public class ActionConfiguration : IEntityTypeConfiguration<Action>
    {
        /// <summary>
        /// Configures the entity properties and relationships.
        /// </summary>
        /// <param name="builder">The entity type builder used to configure the entity.</param>
        public void Configure(EntityTypeBuilder<Action> builder)
        {
            builder.Property(e => e.Name).IsRequired();
            builder.Property(e => e.Code).IsRequired();
            builder.HasIndex(e => e.Name).IsUnique();
            builder.HasIndex(e => e.Code).IsUnique();
        }
    }
}
