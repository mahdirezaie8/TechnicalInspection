using App.Domain.Core.Entities;
using App.Domain.Core.Enums;

namespace App.Domain.Core.Dtos
{
    public class ShowRequestDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string NationalCode { get; set; }
        public string PlateNumber { get; set; }
        public string Model { get; set; }
        public CompanyTypeEnum CompanyType { get; set; }
        public DateTime CreateAt { get; set; }
        public StatusEnum Status { get; set; }
    }
}
