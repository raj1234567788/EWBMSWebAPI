using EWBMSAPI.Data;
using EWBMSAPI.Database;
using EWBMSAPI.Service;

namespace EWBMSAPI.DependencyInjection
{
    public static  class ServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
        {
            services.AddSingleton<PostgreSqlConnection>();
            services.AddScoped<ILoginRepository, LoginRepository>();
            services.AddScoped<ILoginService, LoginService>();
            return services;
        }
    }
}
