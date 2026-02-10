using AutoRepairService.Models.Dto;

namespace AutoRepairService.DL.Interfaces
{
    public interface ICustomerRepository
    {
        void AddCustomer(Customer customer);

        List<Customer> GetAllCustomers();

        Customer? GetById(Guid id);
    }
}
