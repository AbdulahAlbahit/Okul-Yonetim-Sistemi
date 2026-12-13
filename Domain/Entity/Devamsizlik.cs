using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class Devamsizlik
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Ogrenci")]
        public int OgrenciId { get; set; }
        public Ogrenci Ogrenci { get; set; }

        [ForeignKey("Donem")]
        public int DonemId { get; set; }
        public Donem Donem { get; set; }

        [ForeignKey("Ders")]
        public int? DersId { get; set; }
        public Ders Ders { get; set; }

        public DateOnly Tarih { get; set; }
        public DevamsizlikTuru Tur { get; set; }
        public DevamsizlikSuresi Sure { get; set; }
        public float GunKarsiligi { get; set; }
        public string? Aciklama { get; set; }

        [ForeignKey("KaydedenPersonel")]
        public int? KaydedenPersonelId { get; set; }
        public Personel KaydedenPersonel { get; set; }

        [ForeignKey("KaydedenUser")]
        public int KaydedenUserId { get; set; }
        public User KaydedenUser { get; set; }
    }
}
