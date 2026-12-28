namespace CvSite.Data.Models
{
    public class Experience
    {
        public int Id { get; set; }
        public string Company { get; set; } = "";
        public string Role { get; set; } = "";
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string UserId { get; set; } = "";
        public User User { get; set; } = null!;
    }
}
