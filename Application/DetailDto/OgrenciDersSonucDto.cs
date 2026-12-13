namespace Application.DetailDto
{
    public class OgrenciDersSonucDto
    {
        public string OgrenciAdSoyad { get; set; } = string.Empty;
        public string DersAdi { get; set; } = string.Empty;
        public float? Yazili1Notu { get; set; }
        public float? Yazili2Notu { get; set; }
        public float? Performans1Notu { get; set; }
        public float? Performans2Notu { get; set; }
        public float? ProjeNotu { get; set; }
        public float Ortalama { get; set; }
        public string Durum { get; set; } = string.Empty;
    }
}
