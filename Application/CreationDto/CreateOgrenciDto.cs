using System;

namespace Application.CreationDto
{
    public class CreateOgrenciDto
    {
        public string Ogrenci_No { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string SecondName { get; set; } = string.Empty;
        public DateOnly? DogumTarihi { get; set; }
        public int Sinif_Id { get; set; }
        public int Veli_Id { get; set; }
    }
}
