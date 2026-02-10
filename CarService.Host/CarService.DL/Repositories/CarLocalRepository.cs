using AutoRepairService.DL.Interfaces;
using AutoRepairService.DL.LocalDb;
using AutoRepairService.Models.Dto;

namespace AutoRepairService.DL.Repositories
{
    internal class CarLocalRepository : ICarRepository
    {
        public void AddCar(Car car)
        {
            StaticDb.Cars.Add(car);
        }

        public void DeleteCar(Guid id)
        {
            var car = StaticDb.Cars.FirstOrDefault(c => c.Id == id);
            if (car != null)
            {
                StaticDb.Cars.Remove(car);
            }
        }

        public List<Car> GetAllCars()
        {
            return StaticDb.Cars;
        }

        public Car? GetById(Guid id)
        {
            return StaticDb.Cars.FirstOrDefault(c => c.Id == id);
        }
    }
}
