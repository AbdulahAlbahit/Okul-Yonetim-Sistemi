using System.Collections.Generic;

namespace Application.DetailDto
{
    public class DersDetailDto
    {
        public int Ders_Id { get; set; }
        public string DersAdi { get; set; } = string.Empty;
        public List<HocaBilgi> hocaBilgis { get; set; } = new List<HocaBilgi>();
    }
}
