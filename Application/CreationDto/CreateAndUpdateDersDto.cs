using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateAndUpdateDersDto
    {
        [Required(ErrorMessage = "Name gerekli")]
        public string DersAdi { get; set; } = string.Empty;
    }
}
