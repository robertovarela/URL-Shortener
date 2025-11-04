using Microsoft.EntityFrameworkCore;
using RDS.Core.Entities;
using RDS.Core.Interfaces;

namespace RDS.Infraestructure.Repositories
{
    public class ShortUrlRepository(ApplicationDbContext context) : IShortUrlRepository
    {
        public async Task<ShortUrl?> AddAsync(ShortUrl shortUrl)
        {
            await context.ShortUrls.AddAsync(shortUrl);
            await context.SaveChangesAsync();
            return shortUrl;
        }

        public async Task<ShortUrl?> GetByIdAsync(int id)
        {
            return await context.ShortUrls.FindAsync(id);
        }

        public async Task UpdateAsync(ShortUrl shortUrl)
        {
            context.Entry(shortUrl).State = EntityState.Modified;
            await context.SaveChangesAsync();
        }

        public async Task IncrementClickCountAsync(int id)
        {
            // Atualiza por Id de forma performática sem carregar a entidade em memória.
            await context.ShortUrls
                .Where(s => s.Id == id)
                .ExecuteUpdateAsync(updates =>
                    updates.SetProperty(
                        s => s.ClickCount,
                        s => s.ClickCount + 1
                    )
                );
        }
    }
}