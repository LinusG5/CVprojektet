namespace CvSite.Web.Models
{
    public class ProjectViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        // True if the logged in user is the one who created the project
        public bool CanEdit { get; set; }

        // True if the logged in user is part of the project (can choose to join or leave)
        public bool IsMember { get; set; }

        public List<ProjectMemberViewModel> Members { get; set; } = new();
    }
}
