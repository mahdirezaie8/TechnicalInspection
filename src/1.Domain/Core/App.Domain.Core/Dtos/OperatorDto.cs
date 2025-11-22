namespace App.Domain.Core.Dtos
{
    public class OperatorDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public bool IsActive { get; set; } = false;
    }
}
