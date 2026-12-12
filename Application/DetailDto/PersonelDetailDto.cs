using Domain.Entity;

namespace Application.DetailDto
{
    public class PersonelDetailDto
    {
        public int PerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public string? email { get; set; }
        public int? age { get; set; }
        public JobTitle jobTitle { get; set; }
        public string? UzmanAlani { get; set; }
        public int? DersId { get; set; }
        public string? DersAdi { get; set; }
    }
}
