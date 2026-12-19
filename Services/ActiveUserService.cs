using Book.Interfaces;
using Book.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Book.Services
{
    public class ActiveUserService : IActiveUser
    {
        public User ActiveUser { get; private set; }

        public ActiveUserService(IHttpContextAccessor context)
        {
            // ה-Claim נקרא מהטוקן שהוזן ב-JwtBearerMiddleware (lifetime אחרי ה-HTTP)
            var userId = context.HttpContext?.User?.FindFirst("Id");
            if (userId != null)
            {
                ActiveUser = new User
                {
                    Id = int.Parse(userId.Value)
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
