using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Personel> Personels { get; set; }
        public DbSet<Ogrenci> Ogrencis { get; set; }
        public DbSet<Sinav> Sinavs { get; set; }
        public DbSet<Ders> Derss { get; set; }
        public DbSet<Veli> Velis { get; set; }
        public DbSet<Program> Programs { get; set; }
        public DbSet<OgrenciSinav> OgrenciSinavs { get; set; }
        public DbSet<Sinif> Sinifs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AkademikYil> AkademikYillar { get; set; }
        public DbSet<Donem> Donemler { get; set; }
        public DbSet<Bildirim> Bildirimler { get; set; }
        public DbSet<Duyuru> Duyurular { get; set; }
        public DbSet<DuyuruSinif> DuyuruSiniflar { get; set; }
        public DbSet<Devamsizlik> Devamsizliklar { get; set; }
        public DbSet<Mufredat> Mufredatlar { get; set; }
        public DbSet<DersAtama> DersAtamalar { get; set; }
        public DbSet<OgrenciKayit> OgrenciKayitlar { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var foreignKeys = modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys());

            foreach (var relationship in foreignKeys)
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<Personel>()
                .HasMany(a => a.Programs)
                .WithOne(a => a.Personel)
                .HasForeignKey(a => a.Per_id);

            modelBuilder.Entity<Personel>()
                .HasMany(a => a.Sinavs)
                .WithOne(a => a.personel)
                .HasForeignKey(a => a.Hoca_Id);

            modelBuilder.Entity<Personel>()
                .HasOne(c => c.Ders)
                .WithMany(c => c.Personels)
                .HasForeignKey(a => a.DersId)
                .IsRequired(false);

            modelBuilder.Entity<Ders>()
                .HasMany(a => a.Sinavlar)
                .WithOne(a => a.ders)
                .HasForeignKey(a => a.Ders_Id);

            modelBuilder.Entity<Ders>()
                .HasMany(a => a.Programs)
                .WithOne(a => a.ders)
                .HasForeignKey(a => a.ders_Id);

            modelBuilder.Entity<Ders>()
                .HasIndex(d => d.DersAdi)
                .IsUnique();

            modelBuilder.Entity<OgrenciSinav>()
                .HasOne(os => os.Ogrenci)
                .WithMany(o => o.OgrenciSinavs)
                .HasForeignKey(os => os.Ogrenci_id);

            modelBuilder.Entity<OgrenciSinav>()
                .HasOne(os => os.Sinav)
                .WithMany(s => s.OgrenciSinavs)
                .HasForeignKey(os => os.Sinav_id);

            modelBuilder.Entity<OgrenciSinav>()
                .HasIndex(os => new { os.Ogrenci_id, os.Sinav_id })
                .IsUnique();

            modelBuilder.Entity<Ogrenci>()
                .HasOne(a => a.sinif)
                .WithMany(a => a.Ogrenciler)
                .HasForeignKey(a => a.Sinif_Id);

            modelBuilder.Entity<Ogrenci>()
                .HasOne(a => a.veli)
                .WithMany(a => a.Ogrenciler)
                .HasForeignKey(a => a.Veli_Id);

            modelBuilder.Entity<Sinif>()
                .HasMany(a => a.programs)
                .WithOne(a => a.Sinif)
                .HasForeignKey(a => a.Sinif_id);

            modelBuilder.Entity<Sinif>()
                .HasOne(s => s.AkademikYil)
                .WithMany(a => a.Siniflar)
                .HasForeignKey(s => s.AkademikYilId)
                .IsRequired(false);

            modelBuilder.Entity<Sinif>()
                .HasIndex(s => new { s.SinifNo, s.AkademikYilId })
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(a => a.Ogrenci)
                .WithOne(a => a.User)
                .HasForeignKey<User>(a => a.Ogrenci_id);

            modelBuilder.Entity<User>()
                .HasOne(a => a.Personel)
                .WithOne(a => a.User)
                .HasForeignKey<User>(a => a.personel_id);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.GirisNo)
                .IsUnique();

            modelBuilder.Entity<Ogrenci>()
                .HasIndex(a => a.Ogrenci_No)
                .IsUnique();

            modelBuilder.Entity<Personel>()
                .HasIndex(a => a.TC)
                .IsUnique();

            modelBuilder.Entity<AkademikYil>()
                .HasIndex(a => a.Ad)
                .IsUnique();

            modelBuilder.Entity<Donem>()
                .HasOne(d => d.AkademikYil)
                .WithMany(a => a.Donemler)
                .HasForeignKey(d => d.AkademikYilId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sinav>()
                .HasOne(s => s.Sinif)
                .WithMany(sn => sn.Sinavlar)
                .HasForeignKey(s => s.Sinif_Id)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sinav>()
                .HasOne(s => s.DersAtama)
                .WithMany(da => da.Sinavlar)
                .HasForeignKey(s => s.DersAtamaId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sinav>()
                .HasOne(s => s.Donem)
                .WithMany(d => d.Sinavlar)
                .HasForeignKey(s => s.DonemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Program>()
                .HasOne(p => p.Donem)
                .WithMany(d => d.Programlar)
                .HasForeignKey(p => p.DonemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<DuyuruSinif>()
                .HasKey(ds => new { ds.DuyuruId, ds.SinifId });

            modelBuilder.Entity<DuyuruSinif>()
                .HasOne(ds => ds.Duyuru)
                .WithMany(d => d.HedefSiniflar)
                .HasForeignKey(ds => ds.DuyuruId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DuyuruSinif>()
                .HasOne(ds => ds.Sinif)
                .WithMany(s => s.DuyuruSiniflar)
                .HasForeignKey(ds => ds.SinifId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Duyuru>()
                .HasOne(d => d.YayinlayanPersonel)
                .WithMany(p => p.Duyurular)
                .HasForeignKey(d => d.YayinlayanPersonelId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Duyuru>()
                .HasOne(d => d.YayinlayanUser)
                .WithMany()
                .HasForeignKey(d => d.YayinlayanUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bildirim>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bildirimler)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bildirim>()
                .HasOne(b => b.GonderenPersonel)
                .WithMany(p => p.GonderilenBildirimler)
                .HasForeignKey(b => b.GonderenPersonelId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bildirim>()
                .HasOne(b => b.GonderenUser)
                .WithMany()
                .HasForeignKey(b => b.GonderenUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Devamsizlik>()
                .HasOne(d => d.Ogrenci)
                .WithMany(o => o.Devamsizliklar)
                .HasForeignKey(d => d.OgrenciId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Devamsizlik>()
                .HasOne(d => d.Donem)
                .WithMany(dn => dn.Devamsizliklar)
                .HasForeignKey(d => d.DonemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Devamsizlik>()
                .HasOne(d => d.Ders)
                .WithMany(dr => dr.Devamsizliklar)
                .HasForeignKey(d => d.DersId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Devamsizlik>()
                .HasOne(d => d.KaydedenPersonel)
                .WithMany(p => p.AlinanYoklamalar)
                .HasForeignKey(d => d.KaydedenPersonelId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Devamsizlik>()
                .HasOne(d => d.KaydedenUser)
                .WithMany()
                .HasForeignKey(d => d.KaydedenUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mufredat>()
                .HasOne(m => m.AkademikYil)
                .WithMany(a => a.Mufredatlar)
                .HasForeignKey(m => m.AkademikYilId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mufredat>()
                .HasOne(m => m.Ders)
                .WithMany(d => d.Mufredatlar)
                .HasForeignKey(m => m.DersId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mufredat>()
                .HasIndex(m => new { m.AkademikYilId, m.Seviye, m.Alan, m.DersId })
                .IsUnique();

            modelBuilder.Entity<DersAtama>()
                .HasOne(da => da.Personel)
                .WithMany(p => p.DersAtamalar)
                .HasForeignKey(da => da.PersonelId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DersAtama>()
                .HasOne(da => da.Ders)
                .WithMany(d => d.DersAtamalar)
                .HasForeignKey(da => da.DersId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DersAtama>()
                .HasOne(da => da.Sinif)
                .WithMany(s => s.DersAtamalar)
                .HasForeignKey(da => da.SinifId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DersAtama>()
                .HasOne(da => da.AkademikYil)
                .WithMany(a => a.DersAtamalar)
                .HasForeignKey(da => da.AkademikYilId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DersAtama>()
                .HasIndex(da => new { da.SinifId, da.DersId, da.AkademikYilId })
                .IsUnique();

            modelBuilder.Entity<OgrenciKayit>()
                .HasOne(ok => ok.Ogrenci)
                .WithMany(o => o.OgrenciKayitlar)
                .HasForeignKey(ok => ok.OgrenciId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OgrenciKayit>()
                .HasOne(ok => ok.Sinif)
                .WithMany(s => s.OgrenciKayitlar)
                .HasForeignKey(ok => ok.SinifId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OgrenciKayit>()
                .HasOne(ok => ok.AkademikYil)
                .WithMany(a => a.OgrenciKayitlar)
                .HasForeignKey(ok => ok.AkademikYilId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OgrenciKayit>()
                .HasIndex(ok => new { ok.OgrenciId, ok.AkademikYilId })
                .IsUnique();
        }
    }
}
