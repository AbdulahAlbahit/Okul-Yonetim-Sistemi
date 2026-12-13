using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class Sinav
    {
        [Key]
        public int Sinav_Id { get; set; }
        public SinavType SinavType { get; set; }
        public DateOnly SinavTarihi { get; set; }

        [ForeignKey("ders")]
        public int Ders_Id { get; set; }
        public Ders ders { get; set; }

        [ForeignKey("personel")]
        public int Hoca_Id { get; set; }
        public Personel personel { get; set; }

        [ForeignKey("Sinif")]
        public int? Sinif_Id { get; set; }
        public Sinif Sinif { get; set; }

        public int? DersAtamaId { get; set; }
        public DersAtama DersAtama { get; set; }

        public int? DonemId { get; set; }
        public Donem Donem { get; set; }

        public ICollection<OgrenciSinav> OgrenciSinavs { get; set; }
    }
}
