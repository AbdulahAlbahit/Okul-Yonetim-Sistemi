using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entity
{
    public class Ders
    {
        [Key]
        public int Ders_Id { get; set; }
        public string DersAdi { get; set; }

        public ICollection<Personel> Personels { get; set; }
        public ICollection<Sinav> Sinavlar { get; set; }
        public ICollection<Program> Programs { get; set; }
        public ICollection<Devamsizlik> Devamsizliklar { get; set; }
        public ICollection<Mufredat> Mufredatlar { get; set; }
        public ICollection<DersAtama> DersAtamalar { get; set; }
    }
}
