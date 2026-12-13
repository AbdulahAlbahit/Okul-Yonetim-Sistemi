namespace Application.DetailDto
{
    public class DersAtamaDetailDto
    {
        public int Id { get; set; }
        public int PersonelId { get; set; }
        public string PersonelAd { get; set; } = string.Empty;
        public int DersId { get; set; }
        public string DersAdi { get; set; } = string.Empty;
        public int SinifId { get; set; }
        public string SinifNo { get; set; } = string.Empty;
        public int AkademikYilId { get; set; }
        public string AkademikYilAd { get; set; } = string.Empty;
    }
}

