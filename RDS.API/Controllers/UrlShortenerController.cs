using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using RDS.Core.Interfaces;
using HashidsNet;
using RDS.Core.Entities;

namespace RDS.API.Controllers
{
    [ApiController]
    [Route("")]
    public class UrlShortenerController(
        IUrlShorteningService urlShorteningService,
        IShortUrlRepository shortUrlRepository,
        IHashids hashids) : ControllerBase
    {
        /// <summary>
        /// Cria uma nova URL encurtada.
        /// </summary>
        /// <param name="request">O objeto contendo a URL longa a ser encurtada.</param>
        /// <returns>A URL encurtada completa.</returns>
        [HttpPost]
        [Route("shorten")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateShortUrl([FromBody] ShortenUrlRequest request)
        {
            if (!Uri.TryCreate(request.LongUrl, UriKind.Absolute, out _))
            {
                return BadRequest("A URL fornecida não é válida.");
            }

            var result = await urlShorteningService.CreateShortUrlAsync(request.LongUrl);

            if (result == null)
            {
                return BadRequest("Não foi possível criar a URL encurtada.");
            }

            var shortcode = hashids.Encode(result.Id);
            var shortUrl = $"{Request.Scheme}://{Request.Host}/{shortcode}";
            return Ok(shortUrl);
        }

        /// <summary>
        /// Redireciona ou retorna a URL longa original a partir de um código curto.
        /// Se o header 'Accept' contiver 'application/json', retorna o JSON.
        /// Caso contrário, redireciona o navegador.
        /// </summary>
        /// <param name="shortCode">O código da URL encurtada.</param>
        [HttpGet]
        [Route("{shortCode}")]
        [ProducesResponseType(StatusCodes.Status302Found)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(LongUrlResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> HandleShortUrl([FromRoute] string shortCode)
        {
            // Decodifica o shortCode para um Id e busca por Id
            ShortUrl? url = null;
            int? id = null;
            try
            {
                var decoded = hashids.DecodeLong(shortCode);
                if (decoded is { Length: > 0 })
                {
                    id = (int)decoded[0];
                    url = await shortUrlRepository.GetByIdAsync(id.Value);
                }
            }
            catch
            {
                // Ignora erros de decodificação
            }

            if (url == null)
            {
                return NotFound();
            }

            if (id.HasValue)
            {
                _ = shortUrlRepository.IncrementClickCountAsync(id.Value);
            }

            // Detecta se o cliente espera JSON (fetch/AJAX/Swagger UI)
            var wantsJson =
                (Request.Headers.TryGetValue("Accept", out var accept) && accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
                || (Request.Headers.TryGetValue("X-Requested-With", out var xrw) && xrw.ToString().Equals("XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
                || (Request.Headers.TryGetValue("sec-fetch-mode", out var sfm) && sfm.ToString().Equals("cors", StringComparison.OrdinalIgnoreCase))
                || (Request.Headers.TryGetValue("Referer", out var referer) && referer.ToString().Contains("/swagger", StringComparison.OrdinalIgnoreCase))
                || (Request.Headers.ContainsKey("Origin"));

            if (wantsJson)
            {
                // Para chamadas de API (fetch), retorna a URL como dados para que o cliente decida se redireciona.
                return Ok(new LongUrlResponse { LongUrl = url.LongUrl });
            }

            // Para todos os outros casos (navegador), faz o redirect
            return Redirect(url.LongUrl);
        }
    }

    public class ShortenUrlRequest
    {
        [Required]
        public string LongUrl { get; set; } = string.Empty;
    }

    public class LongUrlResponse
    {
        public string LongUrl { get; set; } = string.Empty;
    }
}
