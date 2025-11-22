using App.Domain.Core.Enums;

namespace App.Domain.Core.Dtos
{
    public class UpdateRequestDto
    {
        public int requestid { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
        public DateTime DateTime { get; set; }
        public CompanyTypeEnum CompanyTypeEnum { get; set; }
    }
}
