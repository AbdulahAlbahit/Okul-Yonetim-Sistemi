namespace Application.DetailDto
{
    public class MufredatDetailDto
    {
        public int Id { get; set; }
        public int AkademikYilId { get; set; }
        public string AkademikYilAd { get; set; } = string.Empty;
        public int Seviye { get; set; }
        public string Alan { get; set; } = string.Empty;
        public int DersId { get; set; }
        public string DersAdi { get; set; } = string.Empty;
        public int HaftalikSaat { get; set; }
    }
}

