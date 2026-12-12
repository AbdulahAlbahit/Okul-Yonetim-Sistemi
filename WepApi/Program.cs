using Application;
using Domain.Interface;
using Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Text;
using WepApi.Middleware;

namespace WepApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.SetIsOriginAllowed(origin =>
                        Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.IsLoopback)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            var jwtKey = builder.Configuration["Jwt:Key"]!;
            var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
            var jwtAudience = builder.Configuration["Jwt:Audience"]!;

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtAudience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = async context =>
                        {
                            var userIdStr = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                            var versionStr = context.Principal?.FindFirst("TokenVersion")?.Value;

                            if (!int.TryParse(userIdStr, out int userId) || !int.TryParse(versionStr, out int tokenVersion))
                            {
                                context.Fail("Geçersiz oturum bilgisi.");
                                return;
                            }

                            var userRepo = context.HttpContext.RequestServices.GetRequiredService<IUserRepo>();
                            var user = await userRepo.GetByIdAsync(userId);
                            if (user == null || user.TokenVersion != tokenVersion)
                            {
                                context.Fail("Oturum geçersiz kılınmış. Lütfen tekrar giriş yapın.");
                                return;
                            }

                            context.HttpContext.Items["IsFirstLogin"] = user.IsFirstLogin;
                        }
                    };
                });

            builder.Services.AddAuthorization();

            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Token değerini giriniz."
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            builder.Services.AddBusinessServices();
            builder.Services.AddDataAccessServices(builder.Configuration);
            builder.Services.AddAutoMapper(typeof(MappingProfile));

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                dbContext.Database.Migrate();
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseHttpsRedirection();

            app.UseCors("AllowFrontend");

            app.UseAuthentication();
            app.UseMiddleware<FirstLoginMiddleware>();
            app.UseAuthorization();

            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                if (!context.Users.Any())
                {
                    var adminUser = new Domain.Entity.User
                    {
                        GirisNo = "admin",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                        Role = Domain.Entity.Role.Mudur,
                        IsFirstLogin = true,
                        TokenVersion = 1
                    };
                    context.Users.Add(adminUser);
                    context.SaveChanges();

                    Console.WriteLine("╔════════════════════════════════════════════╗");
                    Console.WriteLine("║  KURUCU MÜDÜR HESABI OLUŞTURULDU!         ║");
                    Console.WriteLine("║  GirisNo: admin   |   Şifre: admin123     ║");
                    Console.WriteLine("║  İlk girişte şifrenizi değiştirin!        ║");
                    Console.WriteLine("╚════════════════════════════════════════════╝");
                }
            }

            app.Run();
        }
    }
}
