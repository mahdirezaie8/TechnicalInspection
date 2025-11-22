using App.Domain.Core.Entities;

namespace App.Domain.Core.Dtos
{
    public class CreateCarDto
    {
        public string PlateNumber { get; set; }
        public int carModelId { get; set; }
        public int UserId { get; set; }
        public int ProductionYear { get; set; }
    }
}
