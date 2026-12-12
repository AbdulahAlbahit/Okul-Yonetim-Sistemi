using System;
using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateDonemDto
    {
        [Required(ErrorMessage = "Dönem adı zorunludur. Örn: 1. Dönem")]
        public string Ad { get; set; }

        [Required]
        public DateOnly BaslangicTarihi { get; set; }

        [Required]
        public DateOnly BitisTarihi { get; set; }

        [Required]
        public int AkademikYilId { get; set; }
    }
}
