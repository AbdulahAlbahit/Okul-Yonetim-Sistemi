using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entity
{
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? GirisNo { get; set; }
        [Required]
        public string Islem { get; set; }
        [Required]
        public string EntityAdi { get; set; }
        public string? EntityId { get; set; }
        public string? Detay { get; set; }
        public DateTime Tarih { get; set; } = DateTime.UtcNow;
    }
}

