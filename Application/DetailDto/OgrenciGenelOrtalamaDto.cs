using System.Collections.Generic;

namespace Application.DetailDto
{
    public class DersOrtalamaItemDto
    {
        public int DersId { get; set; }
        public string DersAdi { get; set; } = string.Empty;
        public int HaftalikSaat { get; set; }
        public float Ortalama { get; set; }
    }

    public class OgrenciGenelOrtalamaDto
    {
        public int OgrenciId { get; set; }
        public string OgrenciAdSoyad { get; set; } = string.Empty;
        public int DonemId { get; set; }
        public string DonemAd { get; set; } = string.Empty;
        public List<DersOrtalamaItemDto> DersOrtalamalari { get; set; } = new();
        public float NormalOrtalama { get; set; }
        public float AgirlikliOrtalama { get; set; }
    }
}

