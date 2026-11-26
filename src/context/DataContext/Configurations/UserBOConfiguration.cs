namespace DataContext.Configurations
{
    using Authentication.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Configures the <see cref="UserBO"/> entity mapping, index, and relationship with <see cref="Role"/>.
    /// </summary>
    public class UserBOConfiguration : IEntityTypeConfiguration<UserBO>
    {
        /// <summary>
        /// Configures the entity properties and relationships.
        /// </summary>
        /// <param name="builder">The entity type builder used to configure the entity.</param>
        public void Configure(EntityTypeBuilder<UserBO> builder)
        {
            builder.ToTable("UserBO");
            builder.Ignore(c => c.PhoneNumber);
            builder.Ignore(c => c.PhoneNumberConfirmed);
            builder.Ignore(c => c.TwoFactorEnabled);
            builder.Ignore(c => c.LockoutEnd);
            builder.Ignore(c => c.LockoutEnabled);
            builder.Ignore(c => c.AccessFailedCount);

            builder.HasIndex(e => e.UserName).IsUnique();
            builder.Property(e => e.UserName).HasMaxLength(100);
            builder.HasIndex(e => e.Email).IsUnique();
            builder.Property(e => e.Email).HasMaxLength(100);
            builder.HasOne(e => e.Role)
                  .WithMany(c => c.Users)
                  .HasForeignKey(e => e.RoleId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
