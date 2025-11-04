using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using RDS.Core.Entities;
using RDS.Core.Interfaces;

namespace RDS.Application.Services
{
    public class UrlShorteningService(
        IShortUrlRepository shortUrlRepository,
        ILogger<UrlShorteningService> logger) : IUrlShorteningService
    {
        [SuppressMessage("ReSharper", "InvertIf")]
        public async Task<ShortUrl?> CreateShortUrlAsync(string longUrl)
        {
            try
            {
                // Passo 1: Criar a entidade inicial e salvar para obter o ID.
                var newUrl = new ShortUrl { LongUrl = longUrl };
                var addedUrl = await shortUrlRepository.AddAsync(newUrl);

                if (addedUrl == null || addedUrl.Id == 0)
                {
                    logger.LogError("Falha ao salvar a URL e obter um ID. {LongUrl}", longUrl);
                    return null;
                }

                return addedUrl;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ocorreu um erro inesperado ao criar a URL curta para {LongUrl}", longUrl);
                return null;
            }
        }
    }
}