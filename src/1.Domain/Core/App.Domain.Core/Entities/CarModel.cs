using App.Domain.Core.Enums;

namespace App.Domain.Core.Entities
{
    public class CarModel
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public CompanyTypeEnum CompanyType { get; set; }
        public List<Car> Cars { get; set; } = [];
    }
}
