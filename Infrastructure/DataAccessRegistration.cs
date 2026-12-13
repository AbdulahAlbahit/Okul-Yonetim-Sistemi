using Application.Services;
using Domain.Interface;
using Infrastructure.Repos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DataAccessRegistration
    {
        public static void AddDataAccessServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPersonelRepo, PersoneRepo>();
            services.AddScoped<IDersRepo, DersRepo>();
            services.AddScoped<IVeliRepo, VeliRepo>();
            services.AddScoped<IProgramRepo, ProgramRepo>();
            services.AddScoped<ISinifRepo, SinifRepo>();
            services.AddScoped<IOgrenciRepo, OgrenciRepo>();
            services.AddScoped<ISinavRepo, SinavRepo>();
            services.AddScoped<IOgrenciSinavRepo, OgrenciSinavRepo>();
            services.AddScoped<IUserRepo, UserRepo>();

            services.AddScoped<IAkademikYilRepo, AkademikYilRepo>();
            services.AddScoped<IDonemRepo, DonemRepo>();
            services.AddScoped<IBildirimRepo, BildirimRepo>();
            services.AddScoped<IDuyuruRepo, DuyuruRepo>();
            services.AddScoped<IDevamsizlikRepo, DevamsizlikRepo>();

            services.AddScoped<IMufredatRepo, MufredatRepo>();
            services.AddScoped<IDersAtamaRepo, DersAtamaRepo>();
            services.AddScoped<IOgrenciKayitRepo, OgrenciKayitRepo>();
            services.AddScoped<IAuditLogRepo, AuditLogRepo>();
        }
    }
}
