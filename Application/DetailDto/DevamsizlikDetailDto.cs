using System;

namespace Application.DetailDto
{
    public class DevamsizlikDetailDto
    {
        public int Id { get; set; }
        public int OgrenciId { get; set; }
        public string OgrenciAdSoyad { get; set; }
        public string OgrenciNo { get; set; }
        public int DonemId { get; set; }
        public string DonemAd { get; set; }
        public int? DersId { get; set; }
        public string? DersAdi { get; set; }
        public DateOnly Tarih { get; set; }
        public string Tur { get; set; }
        public string Sure { get; set; }
        public float GunKarsiligi { get; set; }
        public string? Aciklama { get; set; }
        public int? KaydedenPersonelId { get; set; }
        public string KaydedenAd { get; set; }
    }
}
