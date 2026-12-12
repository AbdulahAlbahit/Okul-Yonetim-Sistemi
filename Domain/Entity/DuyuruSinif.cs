namespace Domain.Entity
{
    public class DuyuruSinif
    {
        public int DuyuruId { get; set; }
        public Duyuru Duyuru { get; set; }

        public int SinifId { get; set; }
        public Sinif Sinif { get; set; }
    }
}
