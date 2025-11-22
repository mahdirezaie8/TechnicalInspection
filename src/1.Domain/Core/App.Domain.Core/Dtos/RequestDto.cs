using App.Domain.Core.Entities;
using App.Domain.Core.Enums;

namespace App.Domain.Core.Dtos
{
    public class RequestDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
        public StatusEnum Status { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
