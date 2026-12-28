namespace CvSite.Data.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string CreatedByUserId { get; set; } = "";
        public User CreatedBy { get; set; } = null!;

        public List<UserProject> UserProjects { get; set; } = new();
    }
}
