using Application.CreationDto;
using Application.DetailDto;
using Application.UpdateDto;
using AutoMapper;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreatedPersonelDto, PersonelDetailDto>().ReverseMap();
            CreateMap<CreatedPersonelDto, Personel>().ReverseMap();
            CreateMap<Personel, PersonelDetailDto>()
                .ForMember(dest => dest.DersAdi, opt => opt.MapFrom(src => src.Ders != null ? src.Ders.DersAdi : null));
            CreateMap<UpdatePersonelDto, Personel>().ReverseMap();

            CreateMap<Ders, CreateAndUpdateDersDto>().ReverseMap();
            CreateMap<Ders, DersDetailDto>()
                .ForMember(dest => dest.hocaBilgis, opt => opt.MapFrom(src => src.Personels))
                .ReverseMap();

            CreateMap<Personel, HocaBilgi>()
                .ForMember(dest => dest.Hoca_no, opt => opt.MapFrom(src => src.PerId))
                .ForMember(dest => dest.Hoca_name, opt => opt.MapFrom(src => src.Name))
                .ReverseMap();

            CreateMap<Program, ProgramDetailDto>().ReverseMap();
            CreateMap<Program, ProgramDto>().ReverseMap();

            CreateMap<Sinif, CreateAndUpdateSinifDto>().ReverseMap();
            CreateMap<Sinif, SinifDetailDto>()
                .ForMember(dest => dest.MevcutOgrenciSayisi, opt => opt.MapFrom(src => src.Ogrenciler != null ? src.Ogrenciler.Count : 0))
                .ForMember(dest => dest.AkademikYilAd, opt => opt.MapFrom(src => src.AkademikYil != null ? src.AkademikYil.Ad : null));

            CreateMap<Veli, UpdateAndCreateVeli>().ReverseMap();
            CreateMap<Veli, VeliDetailDto>().ReverseMap();

            CreateMap<Ogrenci, CreateOgrenciDto>().ReverseMap();
            CreateMap<Ogrenci, UpdateOgrenciDto>().ReverseMap();
            CreateMap<Ogrenci, OgrenciDetailDto>()
                .ForMember(dest => dest.Yas, opt => opt.MapFrom(src => CalculateAge(src.DogumTarihi)))
                .ForMember(dest => dest.SinifNo, opt => opt.MapFrom(src => src.sinif != null ? src.sinif.SinifNo : string.Empty))
                .ForMember(dest => dest.Sube, opt => opt.MapFrom(src => src.sinif != null ? src.sinif.Sube : string.Empty))
                .ForMember(dest => dest.Seviye, opt => opt.MapFrom(src => src.sinif != null ? src.sinif.Seviye : 0))
                .ForMember(dest => dest.Alan, opt => opt.MapFrom(src => src.sinif != null ? src.sinif.Alan : string.Empty))
                .ForMember(dest => dest.VeliAd, opt => opt.MapFrom(src => src.veli != null ? src.veli.Name : string.Empty))
                .ForMember(dest => dest.VeliSoyad, opt => opt.MapFrom(src => src.veli != null ? src.veli.SecondName : string.Empty));

            CreateMap<Sinav, CreateSinavDto>().ReverseMap();
            CreateMap<Sinav, UpdateSinavDto>().ReverseMap();
            CreateMap<Sinav, SinavDetailDto>()
                .ForMember(dest => dest.DersAdi, opt => opt.MapFrom(src => src.ders != null ? src.ders.DersAdi : null))
                .ForMember(dest => dest.SinifNo, opt => opt.MapFrom(src => src.Sinif != null ? src.Sinif.SinifNo : null))
                .ForMember(dest => dest.HocaAdi, opt => opt.MapFrom(src => src.personel != null ? src.personel.Name : null))
                .ForMember(dest => dest.DonemAd, opt => opt.MapFrom(src => src.Donem != null ? src.Donem.Ad : null));

            CreateMap<OgrenciSinav, CreateOgrenciSinavDto>().ReverseMap();
            CreateMap<OgrenciSinav, UpdateOgrenciSinavDto>().ReverseMap();
            CreateMap<OgrenciSinav, OgrenciSinavDetailDto>()
                .ForMember(dest => dest.OgrenciAdSoyad, opt => opt.MapFrom(src => src.Ogrenci != null ? $"{src.Ogrenci.Name} {src.Ogrenci.SecondName}" : string.Empty))
                .ForMember(dest => dest.DersAdi, opt => opt.MapFrom(src => src.Sinav != null && src.Sinav.ders != null ? src.Sinav.ders.DersAdi : string.Empty))
                .ForMember(dest => dest.SinifNo, opt => opt.MapFrom(src => src.Sinav != null && src.Sinav.Sinif != null ? src.Sinav.Sinif.SinifNo : null))
                .ForMember(dest => dest.HocaAdi, opt => opt.MapFrom(src => src.Sinav != null && src.Sinav.personel != null ? src.Sinav.personel.Name : string.Empty))
                .ForMember(dest => dest.SinavType, opt => opt.MapFrom(src => src.Sinav != null ? src.Sinav.SinavType.ToString() : string.Empty))
                .ForMember(dest => dest.SinavTarihi, opt => opt.MapFrom(src => src.Sinav != null ? src.Sinav.SinavTarihi : (DateOnly?)null));

            CreateMap<AkademikYil, AkademikYilDetailDto>()
                .ForMember(dest => dest.Donemler, opt => opt.MapFrom(src => src.Donemler))
                .ReverseMap();
            CreateMap<CreateAkademikYilDto, AkademikYil>().ReverseMap();

            CreateMap<Donem, DonemDetailDto>()
                .ForMember(dest => dest.AkademikYilAd, opt => opt.MapFrom(src => src.AkademikYil != null ? src.AkademikYil.Ad : string.Empty))
                .ReverseMap();
            CreateMap<CreateDonemDto, Donem>().ReverseMap();

            CreateMap<Bildirim, BildirimDetailDto>()
                .ForMember(dest => dest.Tip, opt => opt.MapFrom(src => src.Tip.ToString()))
                .ForMember(dest => dest.GonderenAd, opt => opt.MapFrom(src =>
                    src.GonderenPersonel != null ? src.GonderenPersonel.Name :
                    src.GonderenUser != null ? src.GonderenUser.GirisNo : "Sistem"));

            CreateMap<Duyuru, DuyuruDetailDto>()
                .ForMember(dest => dest.HedefRol, opt => opt.MapFrom(src => src.HedefRol.HasValue ? src.HedefRol.Value.ToString() : null))
                .ForMember(dest => dest.TumOkulMu, opt => opt.MapFrom(src => src.HedefSiniflar == null || !src.HedefSiniflar.Any()))
                .ForMember(dest => dest.HedefSiniflar, opt => opt.MapFrom(src =>
                    src.HedefSiniflar != null ? src.HedefSiniflar.Select(ds => ds.Sinif).ToList() : new List<Sinif>()))
                .ForMember(dest => dest.YayinlayanAd, opt => opt.MapFrom(src =>
                    src.YayinlayanPersonel != null ? src.YayinlayanPersonel.Name :
                    src.YayinlayanUser != null ? src.YayinlayanUser.GirisNo : string.Empty));

            CreateMap<Devamsizlik, DevamsizlikDetailDto>()
                .ForMember(dest => dest.OgrenciAdSoyad, opt => opt.MapFrom(src =>
                    src.Ogrenci != null ? $"{src.Ogrenci.Name} {src.Ogrenci.SecondName}" : string.Empty))
                .ForMember(dest => dest.OgrenciNo, opt => opt.MapFrom(src => src.Ogrenci != null ? src.Ogrenci.Ogrenci_No : string.Empty))
                .ForMember(dest => dest.DonemAd, opt => opt.MapFrom(src => src.Donem != null ? src.Donem.Ad : string.Empty))
                .ForMember(dest => dest.DersAdi, opt => opt.MapFrom(src => src.Ders != null ? src.Ders.DersAdi : null))
                .ForMember(dest => dest.Tur, opt => opt.MapFrom(src => src.Tur.ToString()))
                .ForMember(dest => dest.Sure, opt => opt.MapFrom(src => src.Sure.ToString()))
                .ForMember(dest => dest.KaydedenAd, opt => opt.MapFrom(src =>
                    src.KaydedenPersonel != null ? src.KaydedenPersonel.Name :
                    src.KaydedenUser != null ? src.KaydedenUser.GirisNo : string.Empty));

            CreateMap<Mufredat, MufredatDetailDto>()
                .ForMember(dest => dest.AkademikYilAd, opt => opt.MapFrom(src => src.AkademikYil != null ? src.AkademikYil.Ad : string.Empty))
                .ForMember(dest => dest.DersAdi, opt => opt.MapFrom(src => src.Ders != null ? src.Ders.DersAdi : string.Empty));

            CreateMap<DersAtama, DersAtamaDetailDto>()
                .ForMember(dest => dest.PersonelAd, opt => opt.MapFrom(src => src.Personel != null ? src.Personel.Name : string.Empty))
                .ForMember(dest => dest.DersAdi, opt => opt.MapFrom(src => src.Ders != null ? src.Ders.DersAdi : string.Empty))
                .ForMember(dest => dest.SinifNo, opt => opt.MapFrom(src => src.Sinif != null ? src.Sinif.SinifNo : string.Empty))
                .ForMember(dest => dest.AkademikYilAd, opt => opt.MapFrom(src => src.AkademikYil != null ? src.AkademikYil.Ad : string.Empty));

            CreateMap<OgrenciKayit, OgrenciKayitDetailDto>()
                .ForMember(dest => dest.SinifNo, opt => opt.MapFrom(src => src.Sinif != null ? src.Sinif.SinifNo : string.Empty))
                .ForMember(dest => dest.Seviye, opt => opt.MapFrom(src => src.Sinif != null ? src.Sinif.Seviye : 0))
                .ForMember(dest => dest.Sube, opt => opt.MapFrom(src => src.Sinif != null ? src.Sinif.Sube : string.Empty))
                .ForMember(dest => dest.Alan, opt => opt.MapFrom(src => src.Sinif != null ? src.Sinif.Alan : string.Empty))
                .ForMember(dest => dest.AkademikYilAd, opt => opt.MapFrom(src => src.AkademikYil != null ? src.AkademikYil.Ad : string.Empty));

            CreateMap<AuditLog, AuditLogDetailDto>();
        }

        private static int? CalculateAge(DateOnly? dogumTarihi)
        {
            if (!dogumTarihi.HasValue) return null;
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - dogumTarihi.Value.Year;
            if (dogumTarihi.Value > today.AddYears(-age)) age--;
            return age;
        }
    }
}
