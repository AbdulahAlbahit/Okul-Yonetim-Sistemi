using Domain.Entity;
using System;

namespace Application.DetailDto
{
    public class SinavDetailDto
    {
        public int Sinav_Id { get; set; }
        public SinavType SinavType { get; set; }
        public DateOnly SinavTarihi { get; set; }
        public int Ders_Id { get; set; }
        public string? DersAdi { get; set; }
        public int? Sinif_Id { get; set; }
        public string? SinifNo { get; set; }
        public int Hoca_Id { get; set; }
        public string? HocaAdi { get; set; }
        public int? DonemId { get; set; }
        public string? DonemAd { get; set; }
    }
}
