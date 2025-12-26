namespace ReportingMaintenanceIssue.Models.Dtos.DepartmentDto
{
    public class DepartmentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactInfo { get; set; }
        public bool IsActive { get; set; }

        // (Optional) อาจจะนับจำนวนพนักงานส่งไปโชว์ แทนที่จะส่งไปทั้ง List
        public int MemberCount { get; set; }
    }
}
