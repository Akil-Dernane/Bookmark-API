using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class BookmarkConfiguration : IEntityTypeConfiguration<Bookmark>
    {
        public void Configure(EntityTypeBuilder<Bookmark> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(BookmarkConstraints.MaxTitleLength);

            builder.Property(b => b.Url)
                .IsRequired()
                .HasMaxLength(BookmarkConstraints.MaxUrlLength);

            builder.Property(b => b.NormalizedUrl)
                .IsRequired()
                .HasMaxLength(BookmarkConstraints.MaxUrlLength);

            builder.Property(b => b.Note).HasMaxLength(BookmarkConstraints.MaxNoteLength);

            builder.Property(b => b.IsFavorite)
                .IsRequired();

            builder.Property(b => b.CreatedAt)
                .IsRequired();

            builder.HasOne<Collection>()
                .WithMany()
                .HasForeignKey(b => b.CollectionId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => new { b.CollectionId, b.NormalizedUrl })
                .IsUnique();
        }
    }
}
