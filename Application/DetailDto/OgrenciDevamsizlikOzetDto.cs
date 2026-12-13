namespace Application.DetailDto
{
    public class OgrenciDevamsizlikOzetDto
    {
        public int OgrenciId { get; set; }
        public string OgrenciAdSoyad { get; set; }
        public string OgrenciNo { get; set; }
        public int DonemId { get; set; }
        public string DonemAd { get; set; }
        public float ToplamOzursuzGun { get; set; }
        public float ToplamOzurluGun { get; set; }
        public float ToplamFaaliyetGun { get; set; }
        public float GenelToplam { get; set; }
        public bool KritikSinirAsildiMi { get; set; }
        public float KalanOzursuzHakki { get; set; }
        public float KalanToplamHakki { get; set; }
    }
}
