using AutoRepairService.BL.Interfaces;
using AutoRepairService.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AutoRepairService.BL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
        {
            services.AddSingleton<ICarCrudService, CarCrudService>();
            services.AddSingleton<ISellCar, SellCar>();
            return services;
        }
    }
}
