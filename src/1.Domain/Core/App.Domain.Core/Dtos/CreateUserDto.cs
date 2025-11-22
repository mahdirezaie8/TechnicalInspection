namespace App.Domain.Core.Dtos
{
    public class CreateUserDto
    {
        public string FullName { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
    }
}
