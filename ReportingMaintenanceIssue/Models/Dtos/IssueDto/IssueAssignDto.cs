// Models/Dtos/IssueDto/IssueAssignDto.cs
namespace ReportingMaintenanceIssue.Models.Dtos.IssueDto
{
    public class IssueAssignDto
    {
        public int IssueId { get; set; }
        public string AssignedToId { get; set; } // ID ของ Engineer ที่ถูกเลือก
    }
}