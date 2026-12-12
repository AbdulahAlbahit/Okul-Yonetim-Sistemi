using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class OgrenciKayit
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Ogrenci")]
        public int OgrenciId { get; set; }
        public Ogrenci Ogrenci { get; set; }

        [ForeignKey("Sinif")]
        public int SinifId { get; set; }
        public Sinif Sinif { get; set; }

        [ForeignKey("AkademikYil")]
        public int AkademikYilId { get; set; }
        public AkademikYil AkademikYil { get; set; }

        public DateTime KayitTarihi { get; set; } = DateTime.UtcNow;
        public bool AktifMi { get; set; } = true;
    }
}

