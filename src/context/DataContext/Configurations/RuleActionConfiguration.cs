namespace DataContext.Configurations
{
    using Authentication.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Configures the <see cref="RuleAction"/> join entity indexes and relationships with <see cref="Rule"/> and <see cref="Action"/>.
    /// </summary>
    public class RuleActionConfiguration : IEntityTypeConfiguration<RuleAction>
    {
        /// <summary>
        /// Configures the entity properties and relationships.
        /// </summary>
        /// <param name="builder">The entity type builder used to configure the entity.</param>
        public void Configure(EntityTypeBuilder<RuleAction> builder)
        {
            builder.HasIndex(e => e.RuleId);
            builder.HasIndex(e => e.ActionId);
            builder.HasOne(e => e.Action)
                   .WithMany(c => c.RuleActions)
                   .HasForeignKey("ActionId")
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Rule)
                   .WithMany(c => c.RuleActions)
                   .HasForeignKey("RuleId")
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
