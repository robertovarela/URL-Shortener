using RDS.Core.Entities;

namespace RDS.Core.Interfaces
{
    public interface IShortUrlRepository
    {
        Task<ShortUrl?> AddAsync(ShortUrl shortUrl);
        Task<ShortUrl?> GetByIdAsync(int id);
        Task UpdateAsync(ShortUrl shortUrl);
        Task IncrementClickCountAsync(int id);
    }
}