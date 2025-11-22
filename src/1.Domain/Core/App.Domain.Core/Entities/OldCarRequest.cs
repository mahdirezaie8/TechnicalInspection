using App.Domain.Core.Enums;

namespace App.Domain.Core.Entities
{
    public class OldCarRequest
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
        public int CarId { get; set; }
        public Car Car { get; set; }
        public DateTime CreateAt { get; set; }
        public StatusEnum Status { get; set; }
    }
}
