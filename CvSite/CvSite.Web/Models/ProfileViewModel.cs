using CvSite.Data.Models;
namespace CvSite.Web.Models
{
    public class ProfileViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email {  get; set; } = string.Empty;
        public string? Address {  get; set; }
        public string ProfileImagePath { get; set; } = "/images/default-avatar.png";
        public bool IsPrivate { get; set; }
        public bool IsOwner { get; set; }

        public List<Competence> Competences { get; set; } = new();
        public List<Education> Educations { get; set; } = new();
        public List<Experience> Experiences { get; set; } = new();
        public List<Project> Projects { get; set; } = new();


    }
}
