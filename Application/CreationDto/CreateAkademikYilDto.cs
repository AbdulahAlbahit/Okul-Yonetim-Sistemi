using System;
using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateAkademikYilDto
    {
        [Required(ErrorMessage = "Akademik yıl adı zorunludur. Örn: 2025-2026")]
        public string Ad { get; set; }

        [Required]
        public DateOnly BaslangicTarihi { get; set; }

        [Required]
        public DateOnly BitisTarihi { get; set; }
    }
}
