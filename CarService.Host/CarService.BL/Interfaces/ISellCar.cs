using AutoRepairService.Models.Responses;

namespace AutoRepairService.BL.Interfaces
{
    public interface ISellCar
    {
        SellCarResult Sell(Guid carId, Guid customerId);
    }
}