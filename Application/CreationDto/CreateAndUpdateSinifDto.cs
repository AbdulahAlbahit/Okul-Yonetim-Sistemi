using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateAndUpdateSinifDto
    {
        public string? SinifNo { get; set; }

        [Range(1, 12)]
        public int Seviye { get; set; }

        [Required]
        [MaxLength(5)]
        public string Sube { get; set; } = string.Empty;

        public string Alan { get; set; } = "Genel";

        [Range(1, 200)]
        public int Kapasite { get; set; } = 30;

        public int? AkademikYilId { get; set; }
    }
}
