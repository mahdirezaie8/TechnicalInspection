namespace App.Domain.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public List<Car> Cars { get; set; } = [];
        public List<Request> Requests { get; set; } = [];
        public List<OldCarRequest> OldCarRequests { get; set; }= [];
    }
}
