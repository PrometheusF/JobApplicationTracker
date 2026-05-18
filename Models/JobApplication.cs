namespace JobApplicationTracker.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        public string Company { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Status { get; set; } = "Applied";

        public string Notes { get; set; } = string.Empty;

        public DateTime ApplicationDate { get; set; } = DateTime.Today;
    }
}