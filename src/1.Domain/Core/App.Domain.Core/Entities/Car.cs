using App.Domain.Core.Enums;

namespace App.Domain.Core.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public string PlateNumber { get; set; }
        public CarModel CarModel { get; set; }
        public int carModelId { get; set; }
        public User User { get; set; }
        public int UserId { get; set; }
        public int ProductionYear { get; set; }
        public List<Request> Requests { get; set; } = [];
        public List<OldCarRequest> OldCarRequests { get; set; } = [];
        
    }
}
