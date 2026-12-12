using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entity
{
    public class Ogrenci
    {
        [Key]
        public int Id { get; set; }
        public string Ogrenci_No { get; set; }
        public string Name { get; set; }
        public string SecondName { get; set; }
        public DateOnly? DogumTarihi { get; set; }
        public bool hasPassword { get; set; } = false;

        public int Sinif_Id { get; set; }
        public Sinif sinif { get; set; }
        public int Veli_Id { get; set; }
        public Veli veli { get; set; }
        public ICollection<OgrenciSinav> OgrenciSinavs { get; set; }
        public ICollection<Devamsizlik> Devamsizliklar { get; set; }
        public ICollection<OgrenciKayit> OgrenciKayitlar { get; set; }
        public User User { get; set; }
    }
}
