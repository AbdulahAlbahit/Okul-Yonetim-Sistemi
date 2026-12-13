using System;

namespace Application.DetailDto
{
    public class DonemDetailDto
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public DateOnly BaslangicTarihi { get; set; }
        public DateOnly BitisTarihi { get; set; }
        public bool IsActive { get; set; }
        public int AkademikYilId { get; set; }
        public string AkademikYilAd { get; set; }
    }
}
