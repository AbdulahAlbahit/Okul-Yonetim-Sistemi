using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entity
{
    public class Sinif
    {
        [Key]
        public int Sinif_Id { get; set; }
        public string SinifNo { get; set; }
        public int Seviye { get; set; }
        public string Sube { get; set; }
        public string Alan { get; set; } = "Genel";
        public int Kapasite { get; set; } = 30;

        public int? AkademikYilId { get; set; }
        public AkademikYil AkademikYil { get; set; }

        public ICollection<Program> programs { get; set; }
        public ICollection<Ogrenci> Ogrenciler { get; set; }
        public ICollection<DuyuruSinif> DuyuruSiniflar { get; set; }
        public ICollection<OgrenciKayit> OgrenciKayitlar { get; set; }
        public ICollection<DersAtama> DersAtamalar { get; set; }
        public ICollection<Sinav> Sinavlar { get; set; }
    }
}
