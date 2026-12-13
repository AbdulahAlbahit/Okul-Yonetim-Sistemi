using System;

namespace Application.DetailDto
{
    public class OgrenciKayitDetailDto
    {
        public int Id { get; set; }
        public int OgrenciId { get; set; }
        public int SinifId { get; set; }
        public string SinifNo { get; set; } = string.Empty;
        public int Seviye { get; set; }
        public string Sube { get; set; } = string.Empty;
        public string Alan { get; set; } = string.Empty;
        public int AkademikYilId { get; set; }
        public string AkademikYilAd { get; set; } = string.Empty;
        public DateTime KayitTarihi { get; set; }
        public bool AktifMi { get; set; }
    }
}

