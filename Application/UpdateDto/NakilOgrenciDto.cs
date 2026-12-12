using System.ComponentModel.DataAnnotations;

namespace Application.UpdateDto
{
    public class NakilOgrenciDto
    {
        [Required]
        public int YeniSinifId { get; set; }
        public int? AkademikYilId { get; set; }
    }
}

