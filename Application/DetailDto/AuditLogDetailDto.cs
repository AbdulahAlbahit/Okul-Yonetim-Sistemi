using System;

namespace Application.DetailDto
{
    public class AuditLogDetailDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? GirisNo { get; set; }
        public string Islem { get; set; } = string.Empty;
        public string EntityAdi { get; set; } = string.Empty;
        public string? EntityId { get; set; }
        public string? Detay { get; set; }
        public DateTime Tarih { get; set; }
    }
}

