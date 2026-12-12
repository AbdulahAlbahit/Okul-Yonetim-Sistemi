using Domain.Entity;
using System;
using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateDevamsizlikDto
    {
        [Required]
        public int OgrenciId { get; set; }

        public int? DonemId { get; set; }
        public int? DersId { get; set; }

        [Required]
        public DateOnly Tarih { get; set; }

        [Required]
        public DevamsizlikTuru Tur { get; set; }

        [Required]
        public DevamsizlikSuresi Sure { get; set; }

        public float? GunKarsiligi { get; set; }
        public string? Aciklama { get; set; }
    }
}
