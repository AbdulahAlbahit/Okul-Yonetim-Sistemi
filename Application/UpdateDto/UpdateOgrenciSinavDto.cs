using System.ComponentModel.DataAnnotations;

namespace Application.UpdateDto
{
    public class UpdateOgrenciSinavDto
    {
        [Range(0, 100, ErrorMessage = "Not 0 ile 100 arasında olmalıdır.")]
        public float Not { get; set; }
    }
}
