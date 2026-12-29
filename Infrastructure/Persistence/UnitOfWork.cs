using Application.Abstractions.Persistence;
using Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Persistence
{
    public class UnitOfWork(BookmarkDbContext dbContext) : IUnitOfWork
    {
        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation
                })
            {
                throw new ConflictException(
                    "A record with the same unique value already exists.");
            }
        }
    }
}
