using Domain.Entities;
using Domain.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class CollectionConfiguration : IEntityTypeConfiguration<Collection>
    {
        public void Configure(EntityTypeBuilder<Collection> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(CollectionConstraints.MaxNameLength);

            builder.Property(c => c.Description)
                .HasMaxLength(CollectionConstraints.MaxDescriptionLength);

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property<string>("NormalizedName")
                .HasMaxLength(CollectionConstraints.MaxNameLength)
                .HasComputedColumnSql("lower(\"Name\")", stored: true);

            builder.HasIndex("NormalizedName")
                .IsUnique();
        }
    }
}
