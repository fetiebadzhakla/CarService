using AutoRepairService.BL.Interfaces;
using AutoRepairService.Models.Responses;
using AutoRepairService.DL.Interfaces;
using AutoRepairService.Models.Dto;

namespace AutoRepairService.BL.Services
{
    internal class SellCar : ISellCar
    {
        private readonly ICarCrudService _carCrudService;
        private readonly ICustomerRepository _customerRepository;

        public SellCar(ICarCrudService carCrudService, ICustomerRepository customerRepository)
        {
            _carCrudService = carCrudService;
            _customerRepository = customerRepository;
        }

        public SellCarResult Sell(Guid carId, Guid customerId)
        {
            var car = _carCrudService.GetById(carId);
            var customer = _customerRepository.GetById(customerId);

            if (car == null || customer == null)
            {
                throw new ArgumentException("Car or customer not found.");
            }

            return new SellCarResult
            {
                Car = car,
                Customer = customer,
                Price = car.BasePrice - customer.Discount
            };
        }
    }
}
