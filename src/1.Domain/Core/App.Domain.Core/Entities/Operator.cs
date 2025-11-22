namespace App.Domain.Core.Entities
{
    public class Operator
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }=false;
    }
}
