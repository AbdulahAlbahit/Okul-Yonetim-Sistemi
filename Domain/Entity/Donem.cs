using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class Donem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        public DateOnly BaslangicTarihi { get; set; }
        public DateOnly BitisTarihi { get; set; }

        public bool IsActive { get; set; } = false;

        [ForeignKey("AkademikYil")]
        public int AkademikYilId { get; set; }
        public AkademikYil AkademikYil { get; set; }

        public ICollection<Sinav> Sinavlar { get; set; }
        public ICollection<Program> Programlar { get; set; }
        public ICollection<Devamsizlik> Devamsizliklar { get; set; }
    }
}
