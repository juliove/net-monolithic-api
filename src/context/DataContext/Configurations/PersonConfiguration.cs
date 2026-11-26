namespace DataContext.Configurations
{
    using Authentication.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Configures the <see cref="Person"/> entity properties and constraints.
    /// </summary>
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        /// <summary>
        /// Configures the entity properties and relationships.
        /// </summary>
        /// <param name="builder">The entity type builder used to configure the entity.</param>
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.Property(e => e.Name).IsRequired().HasMaxLength(20);
            builder.Property(e => e.LastName).IsRequired().HasMaxLength(20);
            builder.Property(e => e.NickName).HasMaxLength(20);
        }
    }
}
