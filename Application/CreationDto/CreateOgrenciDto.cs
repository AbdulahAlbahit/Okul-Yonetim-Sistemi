using System;
using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateOgrenciDto
    {
        [Length(minimumLength:11,maximumLength:11)]
        [Required(ErrorMessage ="Ogrenci Numarasi Gerekli")]
        public string Ogrenci_No { get; set; } = string.Empty;
        [Required(ErrorMessage = "Ogrenci Adi Gerekli")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Ogrenci Soyadi Gerekli")]
        public string SecondName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Ogrenci Dogum Tarihi Gerekli")]
        public DateOnly? DogumTarihi { get; set; }
        [Required(ErrorMessage = "Ogrenci Sinifi  bilerlenmeli")]
        public int Sinif_Id { get; set; }
        [Required(ErrorMessage = "Ogrenci Velisi  olamli")]
        public int Veli_Id { get; set; }
    }
}
