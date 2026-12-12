using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class DersAtama
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Personel")]
        public int PersonelId { get; set; }
        public Personel Personel { get; set; }

        [ForeignKey("Ders")]
        public int DersId { get; set; }
        public Ders Ders { get; set; }

        [ForeignKey("Sinif")]
        public int SinifId { get; set; }
        public Sinif Sinif { get; set; }

        [ForeignKey("AkademikYil")]
        public int AkademikYilId { get; set; }
        public AkademikYil AkademikYil { get; set; }

        public ICollection<Sinav> Sinavlar { get; set; }
    }
}

