using Application.IServices;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class ServiceRegistratio
    {
        public static void AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IPersonelService, PersonelService>();
            services.AddScoped<IDersService, DersService>();
            services.AddScoped<IVeliService, VeliService>();
            services.AddScoped<ISinifService, SinifService>();
            services.AddScoped<IOgrenciService, OgrenciService>();
            services.AddScoped<ISinavService, SinavService>();
            services.AddScoped<IOgrenciSinavService, OgrenciSinavService>();
            services.AddScoped<IProgramService, ProgramService>();
            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IAkademikYilService, AkademikYilService>();
            services.AddScoped<IDonemService, DonemService>();
            services.AddScoped<IBildirimService, BildirimService>();
            services.AddScoped<IDuyuruService, DuyuruService>();
            services.AddScoped<IDevamsizlikService, DevamsizlikService>();

            services.AddScoped<IMufredatService, MufredatService>();
            services.AddScoped<IDersAtamaService, DersAtamaService>();
            services.AddScoped<IAuditLogService, AuditLogService>();
        }
    }
}
