namespace RDS.Core.Entities
{
    public class ShortUrl
    {
        public int Id { get; set; } // ID interno, será usado para Hashids
        public string LongUrl { get; set; } = string.Empty; // A URL original
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow; // Timestamp da criação
        public int ClickCount { get; set; } = 0; // Opcional: para análise futura
    }
}