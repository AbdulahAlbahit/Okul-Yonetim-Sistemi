using System;
using System.Collections.Generic;

namespace Application.DetailDto
{
    public class DuyuruDetailDto
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime YayinTarihi { get; set; }
        public DateTime? GecerlilikTarihi { get; set; }
        public string? HedefRol { get; set; }
        public bool TumOkulMu { get; set; }
        public List<SinifDetailDto> HedefSiniflar { get; set; }
        public int? YayinlayanPersonelId { get; set; }
        public string YayinlayanAd { get; set; }
    }
}
