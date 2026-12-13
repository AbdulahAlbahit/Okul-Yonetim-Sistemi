using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class Mufredat
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("AkademikYil")]
        public int AkademikYilId { get; set; }
        public AkademikYil AkademikYil { get; set; }

        public int Seviye { get; set; }
        public string Alan { get; set; } = "Genel";

        [ForeignKey("Ders")]
        public int DersId { get; set; }
        public Ders Ders { get; set; }

        public int HaftalikSaat { get; set; }
    }
}

