using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateManuelBildirimDto
    {
        [Required]
        [MinLength(1)]
        public List<int> OgrenciIds { get; set; }

        [Required]
        public string Baslik { get; set; }

        [Required]
        public string Mesaj { get; set; }
    }
}
