namespace ReportingMaintenanceIssue.Models.Dtos.RatingDto
{
    public class RatingResultDto
    {
        public int Id { get; set; }
        public int IssueId { get; set; }
        public string UserName { get; set; } // ชื่อคนให้คะแนน
        public int RatingScore { get; set; }
        public string Comment { get; set; }
        public DateTime RatedAt { get; set; }
    }
}