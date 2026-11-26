namespace DataContext.Configurations
{
    using Authentication.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Configures the <see cref="Rule"/> entity unique indexes on Name, Code, and Url.
    /// </summary>
    public class RuleConfiguration : IEntityTypeConfiguration<Rule>
    {
        /// <summary>
        /// Configures the entity properties and relationships.
        /// </summary>
        /// <param name="builder">The entity type builder used to configure the entity.</param>
        public void Configure(EntityTypeBuilder<Rule> builder)
        {
            builder.HasIndex(e => e.Name).IsUnique();
            builder.HasIndex(e => e.Code).IsUnique();
            builder.HasIndex(e => e.Url).IsUnique();
        }
    }
}
