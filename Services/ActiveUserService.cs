using Book.Interfaces;
using Book.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Book.Services
{
    public class ActiveUserService : IActiveUser
    {
        // null כשאין משתמש מחובר (בקשה בלי טוקן תקין)
        public User? ActiveUser { get; private set; }

        public ActiveUserService(IHttpContextAccessor context)
        {
            // ה-Claim נקרא מהטוקן שהוזן ב-JwtBearerMiddleware (lifetime אחרי ה-HTTP)
            var userId = context.HttpContext?.User?.FindFirst("Id");
            if (userId != null && int.TryParse(userId.Value, out var id))
            {
                ActiveUser = new User
                {
                    Id = id
                };
            }
        }
    }

    public static class BookExtensions
    {
        public static IServiceCollection AddActiveUser(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IActiveUser, ActiveUserService>();
            return services;
        }
    }
}
