using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateMufredatDto
    {
        public int? AkademikYilId { get; set; }

        [Range(1, 12)]
        public int Seviye { get; set; }

        public string Alan { get; set; } = "Genel";

        [Required]
        public int DersId { get; set; }

        [Range(1, 30)]
        public int HaftalikSaat { get; set; }
    }
}

