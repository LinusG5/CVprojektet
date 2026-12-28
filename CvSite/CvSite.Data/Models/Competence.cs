namespace CvSite.Data.Models
{
    public class Competence
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string UserId { get; set; } = "";
        public User User { get; set; } = null!;
    }
}
