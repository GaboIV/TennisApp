namespace TennisApp.Application.DTOs
{
    public class PlayerDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public int Ranking { get; set; }
        public bool IsActive { get; set; }
    }
}