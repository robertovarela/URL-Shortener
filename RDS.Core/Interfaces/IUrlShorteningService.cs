using RDS.Core.Entities;
using System.Threading.Tasks;

namespace RDS.Core.Interfaces
{
    public interface IUrlShorteningService
    {
        Task<ShortUrl?> CreateShortUrlAsync(string longUrl);
    }
}