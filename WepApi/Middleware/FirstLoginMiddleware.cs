using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WepApi.Middleware
{
    public class FirstLoginMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true &&
                context.Items.TryGetValue("IsFirstLogin", out var firstLoginObj) &&
                firstLoginObj is true)
            {
                var path = context.Request.Path;
                bool allowed =
                    path.StartsWithSegments("/Auth/change-password", StringComparison.OrdinalIgnoreCase) ||
                    path.StartsWithSegments("/Auth/logout", StringComparison.OrdinalIgnoreCase);

                if (!allowed)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/problem+json";
                    await context.Response.WriteAsJsonAsync(new ProblemDetails
                    {
                        Status = StatusCodes.Status403Forbidden,
                        Title = "Şifre Değişikliği Zorunlu",
                        Detail = "İlk giriş şifrenizi değiştirmeden bu işlemi gerçekleştiremezsiniz.",
                        Instance = context.Request.Path
                    });
                    return;
                }
            }

            await next(context);
        }
    }
}
