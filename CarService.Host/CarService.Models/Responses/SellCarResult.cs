using AutoRepairService.Models.Dto;

namespace AutoRepairService.Models.Responses
{
    public class SellCarResult
    {
        public required Car Car { get; set; }
        public required Customer Customer { get; set; }
        public decimal Price { get; set; }
    }
}
