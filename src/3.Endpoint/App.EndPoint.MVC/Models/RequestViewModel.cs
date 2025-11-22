namespace App.EndPoint.MVC.Models
{
    public class RequestViewModel
    {
        public string FullName { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string PlateNumber { get; set; }
        public int ProductionYear { get; set; }
        public int CarModelId { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
