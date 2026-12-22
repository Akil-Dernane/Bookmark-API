using Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence
{
    public class BookmarkDbContext : DbContext
    {
        public BookmarkDbContext(DbContextOptions<BookmarkDbContext> options) : base(options)
        {
        }
        public DbSet<Collection> Collections { get; private set; }
        public DbSet<Bookmark> Bookmarks { get; private set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(BookmarkDbContext).Assembly);
        }
    }
}
