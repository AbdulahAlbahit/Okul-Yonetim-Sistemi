using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class Bildirim
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }

        [ForeignKey("GonderenPersonel")]
        public int? GonderenPersonelId { get; set; }
        public Personel GonderenPersonel { get; set; }

        [ForeignKey("GonderenUser")]
        public int? GonderenUserId { get; set; }
        public User GonderenUser { get; set; }

        [Required]
        public string Baslik { get; set; }

        [Required]
        public string Mesaj { get; set; }

        public BildirimTipi Tip { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
