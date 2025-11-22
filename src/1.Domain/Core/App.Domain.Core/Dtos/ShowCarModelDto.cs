using App.Domain.Core.Enums;

namespace App.Domain.Core.Dtos
{
    public class ShowCarModelDto
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public CompanyTypeEnum CompanyType { get; set; }
    }
}
