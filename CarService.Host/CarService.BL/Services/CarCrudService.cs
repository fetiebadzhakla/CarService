using AutoRepairService.BL.Interfaces;
using AutoRepairService.Models.Dto;
using AutoRepairService.DL.Interfaces;

namespace AutoRepairService.BL.Services
{
    internal class CarCrudService : ICarCrudService
    {
        private readonly ICarRepository _carRepository;

        public CarCrudService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public void AddCar(Car car)
        {
            _carRepository.AddCar(car);
        }

        public void DeleteCar(Guid id)
        {
            _carRepository.DeleteCar(id);
        }

        public List<Car> GetAllCars()
        {
            return _carRepository.GetAllCars();
        }

        public Car? GetById(Guid id)
        {
            return _carRepository.GetById(id);
        }
    }
}
