using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace WepApi.Middleware
{
    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (InvalidOperationException ex)
            {
                await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Geçersiz İşlem", ex.Message);
            }
            catch (ArgumentException ex)
            {
                await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Geçersiz Parametre", ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                await WriteProblemAsync(context, StatusCodes.Status403Forbidden, "Erişim Reddedildi", ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                await WriteProblemAsync(context, StatusCodes.Status404NotFound, "Kayıt Bulunamadı", ex.Message);
            }
            catch (DbUpdateException ex)
            {
                logger.LogWarning(ex, "Veritabanı kısıtlama ihlali.");
                string detail = ResolveDbErrorMessage(ex);
                await WriteProblemAsync(context, StatusCodes.Status409Conflict, "Veritabanı Çakışması", detail);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Beklenmeyen bir hata oluştu.");
                await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "Sunucu Hatası", "Sunucu tarafında beklenmeyen bir hata oluştu.");
            }
        }

        private static string ResolveDbErrorMessage(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sqlEx)
            {
                if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    return "Bu kayıt zaten mevcut (benzersiz alan çakışması).";
                if (sqlEx.Number == 547)
                    return "Bu kayıt başka kayıtlarla ilişkili olduğu için işlem tamamlanamadı.";
            }
            return "Veritabanı işlemi sırasında bir çakışma oluştu.";
        }

        private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title, string detail)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
