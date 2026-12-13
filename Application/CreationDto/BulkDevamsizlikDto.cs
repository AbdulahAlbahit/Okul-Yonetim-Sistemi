using Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class BulkDevamsizlikDto
    {
        [Required]
        public int SinifId { get; set; }

        public int? DonemId { get; set; }
        public int? DersId { get; set; }

        [Required]
        public DateOnly Tarih { get; set; }

        [Required]
        [MinLength(1)]
        public List<TopluYoklamaOgrenciDto> Kayitlar { get; set; }
    }

    public class TopluYoklamaOgrenciDto
    {
        [Required]
        public int OgrenciId { get; set; }

        [Required]
        public DevamsizlikTuru Tur { get; set; }

        [Required]
        public DevamsizlikSuresi Sure { get; set; }

        public float? GunKarsiligi { get; set; }
        public string? Aciklama { get; set; }
    }
}
