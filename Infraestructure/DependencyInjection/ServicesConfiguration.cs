using Best_Practices.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Best_Practices.Infraestructure.DependencyInjection
{
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // FIX: en memoria debe ser Singleton para mantener estado mientras corre la app
            services.AddSingleton<IVehicleRepository, MyVehiclesRepository>();
        }
    }
}
