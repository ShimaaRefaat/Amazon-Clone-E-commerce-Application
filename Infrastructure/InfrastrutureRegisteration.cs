using project.Interfaces;
using project.Repository;
using project.UnitOfWorks;

namespace project.Infrastructure
{
    public static class InfrastrutureRegisteration
    {
        public static IServiceCollection infrastructureConfiguration(this IServiceCollection services) {
            services.AddScoped(typeof (IGenericRepository<>),typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
          
            return services;
        }
    }
}
