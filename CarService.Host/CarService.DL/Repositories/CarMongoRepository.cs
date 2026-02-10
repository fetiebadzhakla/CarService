using AutoRepairService.DL.Interfaces;
using AutoRepairService.Models.Configurations;
using AutoRepairService.Models.Dto;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AutoRepairService.DL.Repositories
{
    internal class CarMongoRepository : ICarRepository
    {
        private readonly IOptionsMonitor<MongoDbConfiguration> _mongoDbConfiguration;
        private readonly ILogger<CarMongoRepository> _logger;
        private readonly IMongoCollection<Car> _carsCollection;

        public CarMongoRepository(
            IOptionsMonitor<MongoDbConfiguration> mongoDbConfiguration,
            ILogger<CarMongoRepository> logger)
        {
            _mongoDbConfiguration = mongoDbConfiguration;
            _logger = logger;

            var client = new MongoClient(_mongoDbConfiguration.CurrentValue.ConnectionString);
            var database = client.GetDatabase(_mongoDbConfiguration.CurrentValue.DatabaseName);
            _carsCollection = database.GetCollection<Car>($"{nameof(Car)}s");
        }

        public void AddCar(Car car)
        {
            _carsCollection.InsertOne(car);
        }

        public void DeleteCar(Guid id)
        {
            _carsCollection.DeleteOne(car => car.Id == id);
        }

        public List<Car> GetAllCars()
        {
            return _carsCollection.Find(_ => true).ToList();
        }

        public Car? GetById(Guid id)
        {
            return _carsCollection.Find(c => c.Id == id).FirstOrDefault();
        }
    }
}
