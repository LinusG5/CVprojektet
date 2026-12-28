namespace CvSite.Data.Models
{
    public class Education
    {
        public int Id { get; set; }
        public string School { get; set; } = "";
        public string Program { get; set; } = "";
        public int StartYear { get; set; }
        public int? EndYear { get; set; }
        public string UserId { get; set; } = "";
        public User User { get; set; } = null!;
    }
}
