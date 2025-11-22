using App.Domain.Core.Entities;
using App.Domain.Core.Enums;

namespace App.Domain.Core.Dtos
{
    public class CreateRequestDto
    {
        public int UserId { get; set; }
        public int CarId { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
