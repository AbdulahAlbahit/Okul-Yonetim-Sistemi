using Domain.Entity;
using System;

namespace Application.DetailDto
{
    public class ProgramDetailDto
    {
        public int Program_Id { get; set; }
        public Days Day { get; set; }
        public TimeOnly time { get; set; }
        public int ders_Id { get; set; }
        public string DersName { get; set; } = string.Empty;
        public int Per_id { get; set; }
        public string HocaName { get; set; } = string.Empty;
        public int Sinif_id { get; set; }
        public string Sinif_No { get; set; } = string.Empty;
        public int? DonemId { get; set; }
    }
}
