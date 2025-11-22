using App.Domain.Core.Entities;

namespace App.Domain.Core.Dtos
{
    public class CarDto
    {
        public int Id { get; set; }
        public string PlateNumber { get; set; }
        public int UserId { get; set; }
        public int ProductionYear { get; set; }
    }
}
