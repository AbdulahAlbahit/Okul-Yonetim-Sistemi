namespace Application.DetailDto
{
    public class SinifDetailDto
    {
        public int Sinif_Id { get; set; }
        public string SinifNo { get; set; } = string.Empty;
        public int Seviye { get; set; }
        public string Sube { get; set; } = string.Empty;
        public string Alan { get; set; } = string.Empty;
        public int Kapasite { get; set; }
        public int MevcutOgrenciSayisi { get; set; }
        public int? AkademikYilId { get; set; }
        public string? AkademikYilAd { get; set; }
    }
}
