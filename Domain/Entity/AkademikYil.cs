using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entity
{
    public class AkademikYil
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        public DateOnly BaslangicTarihi { get; set; }
        public DateOnly BitisTarihi { get; set; }

        public bool IsActive { get; set; } = false;

        public ICollection<Donem> Donemler { get; set; }
        public ICollection<Mufredat> Mufredatlar { get; set; }
        public ICollection<Sinif> Siniflar { get; set; }
        public ICollection<DersAtama> DersAtamalar { get; set; }
        public ICollection<OgrenciKayit> OgrenciKayitlar { get; set; }
    }
}
