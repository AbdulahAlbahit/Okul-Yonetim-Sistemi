using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class Duyuru
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Baslik { get; set; }

        [Required]
        public string Icerik { get; set; }

        public DateTime YayinTarihi { get; set; } = DateTime.UtcNow;
        public DateTime? GecerlilikTarihi { get; set; }
        public Role? HedefRol { get; set; }

        public ICollection<DuyuruSinif> HedefSiniflar { get; set; } = new List<DuyuruSinif>();

        [ForeignKey("YayinlayanPersonel")]
        public int? YayinlayanPersonelId { get; set; }
        public Personel YayinlayanPersonel { get; set; }

        [ForeignKey("YayinlayanUser")]
        public int YayinlayanUserId { get; set; }
        public User YayinlayanUser { get; set; }
    }
}
