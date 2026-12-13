using System;
using System.Collections.Generic;

namespace Application.DetailDto
{
    public class AkademikYilDetailDto
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public DateOnly BaslangicTarihi { get; set; }
        public DateOnly BitisTarihi { get; set; }
        public bool IsActive { get; set; }
        public List<DonemDetailDto> Donemler { get; set; }
    }
}
