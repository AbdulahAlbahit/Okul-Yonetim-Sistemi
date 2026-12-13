using System.ComponentModel.DataAnnotations;

namespace Application.UpdateDto
{
    public class OzurluYapDto
    {
        [Required]
        public string Aciklama { get; set; }
    }
}
