using Domain.Entity;
using System;
using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateSinavDto
    {
        [Required]
        public SinavType SinavType { get; set; }
        [Required]
        public int Ders_Id { get; set; }
        [Required]
        public int Hoca_Id { get; set; }
        [Required]
        public int Sinif_Id { get; set; }
        [Required]
        public DateOnly SinavTarihi { get; set; }
        public int? DonemId { get; set; }
    }
}
