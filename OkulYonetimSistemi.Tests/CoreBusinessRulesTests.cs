using Application;
using Application.CreationDto;
using Application.IServices;
using Application.Services;
using Application.UpdateDto;
using AutoMapper;
using Domain.Entity;
using Domain.Interface;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace OkulYonetimSistemi.Tests
{
    public class CoreBusinessRulesTests
    {
        private static IMapper CreateMapper()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            return config.CreateMapper();
        }

        private static IConfiguration CreateJwtConfig()
        {
            return new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "SuperSecretTestKeyForUnitTests1234567890ABCDEF",
                    ["Jwt:Issuer"] = "OkulYonetimSistemi",
                    ["Jwt:Audience"] = "OkulYonetimSistemiClient",
                    ["Jwt:ExpirationHours"] = "8"
                })
                .Build();
        }

        [Fact]
        public async Task AuthService_ChangePassword_ClearsFirstLogin_And_IncrementsTokenVersion()
        {
            var userRepo = new Mock<IUserRepo>();
            var auditService = new Mock<IAuditLogService>();
            var user = new User
            {
                Id = 5,
                GirisNo = "1001",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("1001"),
                Role = Role.Ogrenci,
                IsFirstLogin = true,
                TokenVersion = 1,
                Ogrenci_id = 10
            };

            userRepo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(user);

            var service = new AuthService(userRepo.Object, auditService.Object, CreateJwtConfig());
            var result = await service.ChangePasswordAsync(5, new ChangePasswordDto
            {
                CurrentPassword = "1001",
                NewPassword = "NewSecurePassword123"
            });

            Assert.NotNull(result);
            Assert.False(result!.IsFirstLogin);
            Assert.Equal(2, user.TokenVersion);
            userRepo.Verify(r => r.UpdateAsync(user), Times.Once);
            auditService.Verify(a => a.LogAsync(5, "1001", "SifreDegistirme", "User", "5", null), Times.Once);
        }

        [Fact]
        public async Task AuthService_Logout_IncrementsTokenVersion()
        {
            var userRepo = new Mock<IUserRepo>();
            var auditService = new Mock<IAuditLogService>();
            var user = new User { Id = 7, GirisNo = "admin", TokenVersion = 3 };
            userRepo.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(user);

            var service = new AuthService(userRepo.Object, auditService.Object, CreateJwtConfig());
            await service.LogoutAsync(7);

            Assert.Equal(4, user.TokenVersion);
            userRepo.Verify(r => r.UpdateAsync(user), Times.Once);
        }

        [Fact]
        public async Task DersService_AddDers_ThrowsOnDuplicateName()
        {
            var dersRepo = new Mock<IDersRepo>();
            dersRepo.Setup(r => r.ExistsByNameAsync("Matematik", null)).ReturnsAsync(true);

            var service = new DersService(dersRepo.Object, CreateMapper());

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.AddDersAsync(new CreateAndUpdateDersDto { DersAdi = "Matematik" }));
        }

        [Fact]
        public async Task DersService_GetById_ReturnsNullWhenMissing()
        {
            var dersRepo = new Mock<IDersRepo>();
            dersRepo.Setup(r => r.GetDersByIdAsync(999)).ReturnsAsync((Ders?)null);

            var service = new DersService(dersRepo.Object, CreateMapper());
            var result = await service.GetDersByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task SinifService_Update_ThrowsWhenCapacityLowerThanExistingStudents()
        {
            var sinifRepo = new Mock<ISinifRepo>();
            var yilRepo = new Mock<IAkademikYilRepo>();
            sinifRepo.Setup(r => r.GetSinifById(1)).ReturnsAsync(new Sinif
            {
                Sinif_Id = 1,
                SinifNo = "10-A",
                Seviye = 10,
                Sube = "A",
                Kapasite = 30,
                Ogrenciler = new List<Ogrenci> { new(), new(), new() }
            });

            var service = new SinifService(sinifRepo.Object, yilRepo.Object, CreateMapper());

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.UpdateSinifAsync(1, new CreateAndUpdateSinifDto
                {
                    Seviye = 10,
                    Sube = "A",
                    Kapasite = 2
                }));
        }

        [Fact]
        public async Task OgrenciService_AddOgrenci_ThrowsWhenClassIsFull()
        {
            var ogrenciRepo = new Mock<IOgrenciRepo>();
            var sinifRepo = new Mock<ISinifRepo>();
            var veliRepo = new Mock<IVeliRepo>();
            var userRepo = new Mock<IUserRepo>();
            var kayitRepo = new Mock<IOgrenciKayitRepo>();
            var yilRepo = new Mock<IAkademikYilRepo>();
            var authService = new Mock<IAuthService>();
            var uow = new Mock<IUnitOfWork>();
            var auditService = new Mock<IAuditLogService>();

            ogrenciRepo.Setup(r => r.ExistsByNoAsync("202601", null)).ReturnsAsync(false);
            sinifRepo.Setup(r => r.GetSinifById(1)).ReturnsAsync(new Sinif { Sinif_Id = 1, SinifNo = "9-A", Kapasite = 20 });
            veliRepo.Setup(r => r.GetVeliById(1)).ReturnsAsync(new Veli { Veli_Id = 1 });
            ogrenciRepo.Setup(r => r.CountBySinifIdAsync(1, null)).ReturnsAsync(20);

            var service = new OgrenciService(
                ogrenciRepo.Object, sinifRepo.Object, veliRepo.Object, userRepo.Object,
                kayitRepo.Object, yilRepo.Object, authService.Object, uow.Object,
                auditService.Object, CreateMapper());

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.AddOgrenciAsync(new CreateOgrenciDto
                {
                    Ogrenci_No = "202601",
                    Name = "Ali",
                    SecondName = "Yilmaz",
                    Sinif_Id = 1,
                    Veli_Id = 1
                }));
        }

        [Fact]
        public async Task OgrenciSinavService_AddGrade_ThrowsForDifferentTeacherOrWrongClass()
        {
            var repo = new Mock<IOgrenciSinavRepo>();
            var sinavRepo = new Mock<ISinavRepo>();
            var ogrenciRepo = new Mock<IOgrenciRepo>();
            var donemRepo = new Mock<IDonemRepo>();
            var mufredatRepo = new Mock<IMufredatRepo>();
            var auditService = new Mock<IAuditLogService>();

            sinavRepo.Setup(r => r.GetSinavByIdAsync(10)).ReturnsAsync(new Sinav
            {
                Sinav_Id = 10,
                Hoca_Id = 5,
                Sinif_Id = 2
            });

            ogrenciRepo.Setup(r => r.GetOgrenciByIdAsync(100)).ReturnsAsync(new Ogrenci
            {
                Id = 100,
                Sinif_Id = 3
            });

            var service = new OgrenciSinavService(
                repo.Object, sinavRepo.Object, ogrenciRepo.Object,
                donemRepo.Object, mufredatRepo.Object, auditService.Object, CreateMapper());

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.AddOgrenciSinavAsync(new CreateOgrenciSinavDto { Ogrenci_id = 100, Sinav_id = 10, Not = 80 }, 99));

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.AddOgrenciSinavAsync(new CreateOgrenciSinavDto { Ogrenci_id = 100, Sinav_id = 10, Not = 80 }, 5));
        }

        [Fact]
        public async Task OgrenciSinavService_CalculateGenelOrtalama_ComputesWeightedAverage()
        {
            var repo = new Mock<IOgrenciSinavRepo>();
            var sinavRepo = new Mock<ISinavRepo>();
            var ogrenciRepo = new Mock<IOgrenciRepo>();
            var donemRepo = new Mock<IDonemRepo>();
            var mufredatRepo = new Mock<IMufredatRepo>();
            var auditService = new Mock<IAuditLogService>();

            ogrenciRepo.Setup(r => r.GetOgrenciByIdAsync(1)).ReturnsAsync(new Ogrenci
            {
                Id = 1,
                Name = "Ayse",
                SecondName = "Kaya",
                sinif = new Sinif { Sinif_Id = 1, Seviye = 11, Alan = "Sayisal" }
            });

            donemRepo.Setup(r => r.GetActiveAsync()).ReturnsAsync(new Donem
            {
                Id = 2,
                Ad = "1. Donem",
                AkademikYilId = 1
            });

            mufredatRepo.Setup(r => r.GetAllAsync(1, 11, "Sayisal")).ReturnsAsync(new List<Mufredat>
            {
                new() { DersId = 1, HaftalikSaat = 6 },
                new() { DersId = 2, HaftalikSaat = 2 }
            });

            repo.Setup(r => r.GetOgrenciSinavlarByOgrenciAndDonemAsync(1, 2)).ReturnsAsync(new List<OgrenciSinav>
            {
                new() { Not = 90, Sinav = new Sinav { Ders_Id = 1, ders = new Ders { DersAdi = "Matematik" } } },
                new() { Not = 70, Sinav = new Sinav { Ders_Id = 2, ders = new Ders { DersAdi = "Tarih" } } }
            });

            var service = new OgrenciSinavService(
                repo.Object, sinavRepo.Object, ogrenciRepo.Object,
                donemRepo.Object, mufredatRepo.Object, auditService.Object, CreateMapper());

            var result = await service.CalculateGenelOrtalamaAsync(1);

            Assert.NotNull(result);
            Assert.Equal(80f, result!.NormalOrtalama);
            Assert.Equal(85f, result.AgirlikliOrtalama);
        }

        [Fact]
        public async Task ProgramService_ReplaceWeeklyProgram_ThrowsOnTeacherConflict()
        {
            var programRepo = new Mock<IProgramRepo>();
            var sinifRepo = new Mock<ISinifRepo>();
            var donemRepo = new Mock<IDonemRepo>();
            var mufredatRepo = new Mock<IMufredatRepo>();

            sinifRepo.Setup(r => r.GetSinifById(1)).ReturnsAsync(new Sinif { Sinif_Id = 1, SinifNo = "9-A" });
            donemRepo.Setup(r => r.GetActiveAsync()).ReturnsAsync(new Donem { Id = 1 });
            programRepo.Setup(r => r.GetTeacherConflictsAsync(10, 1, 1)).ReturnsAsync(new List<Program>
            {
                new()
                {
                    Sinif_id = 2,
                    Day = Days.pazartesi,
                    time = new TimeOnly(9, 0),
                    Sinif = new Sinif { SinifNo = "10-B" }
                }
            });

            var service = new ProgramService(
                programRepo.Object, sinifRepo.Object, donemRepo.Object, mufredatRepo.Object, CreateMapper());

            var dto = new UpdateAndCreateProgramDto
            {
                ProgramData = new Dictionary<Days, List<ProgramDto>>
                {
                    [Days.pazartesi] = new List<ProgramDto>
                    {
                        new() { time = new TimeOnly(9, 0), ders_Id = 1, Hoca_Id = 10 }
                    }
                }
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ReplaceWeeklyProgramAsync(1, dto));
        }
    }
}
