using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateOgrenciSinavDto
    {
        [Required]
        public int Ogrenci_id { get; set; }
        [Required]
        public int Sinav_id { get; set; }
        [Range(0, 100, ErrorMessage = "Not 0 ile 100 arasında olmalıdır.")]
        public float Not { get; set; }
    }
}
