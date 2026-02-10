using AutoRepairService.DL.Interfaces;
using AutoRepairService.DL.Repositories;
using AutoRepairService.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;

namespace AutoRepairService.DL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration configuration)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            services.AddSingleton<ICarRepository, CarLocalRepository>();
            services.AddSingleton<ICustomerRepository, CustomerLocalRepository>();

            return services;
        }
    }
}
