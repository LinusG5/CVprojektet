using Microsoft.AspNetCore.Identity;

namespace CvSite.Data.Models
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? Address { get; set; }
        public bool isPrivate { get; set; }
        public bool isActive { get; set; } = true;
        public string? ProfileImagePath { get; set; }
        public int ProfileViews { get; set; }

        public List<Competence> Competences { get; set; } = new();
        public List<Education> Educations { get; set; } = new();
        public List<Experience> Experiences { get; set; } = new();
        public List<UserProject> UserProjects { get; set; } = new();
        public List<Message> ReceivedMessages { get; set; } = new();
    }
}
