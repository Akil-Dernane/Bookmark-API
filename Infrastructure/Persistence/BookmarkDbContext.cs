using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence
{
    public class BookmarkDbContext : DbContext
    {
        public BookmarkDbContext(DbContextOptions<BookmarkDbContext> options) : base(options)
        {
            
        }
    }
}
