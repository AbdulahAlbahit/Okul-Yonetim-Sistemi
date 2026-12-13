using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateDersAtamaDto
    {
        [Required]
        public int PersonelId { get; set; }
        [Required]
        public int DersId { get; set; }
        [Required]
        public int SinifId { get; set; }
        public int? AkademikYilId { get; set; }
    }
}

