namespace CvSite.Data.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; }

        public string SenderName { get; set; } = "";
        public string? FromUserId { get; set; }    
        public User? FromUser { get; set; }

        public string ToUserId { get; set; } = "";
        public User ToUser { get; set; } = null!;
    }
}
