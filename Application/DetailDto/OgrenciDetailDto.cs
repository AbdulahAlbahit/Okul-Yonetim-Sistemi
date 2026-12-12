using System;

namespace Application.DetailDto
{
    public class OgrenciDetailDto
    {
        public int Id { get; set; }
        public string Ogrenci_No { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string SecondName { get; set; } = string.Empty;
        public DateOnly? DogumTarihi { get; set; }
        public int? Yas { get; set; }
        public int Sinif_Id { get; set; }
        public string SinifNo { get; set; } = string.Empty;
        public string Sube { get; set; } = string.Empty;
        public int Seviye { get; set; }
        public string Alan { get; set; } = string.Empty;
        public int Veli_Id { get; set; }
        public string VeliAd { get; set; } = string.Empty;
        public string VeliSoyad { get; set; } = string.Empty;
    }
}
