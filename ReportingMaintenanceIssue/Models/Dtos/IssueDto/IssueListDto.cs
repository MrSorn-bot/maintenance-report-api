namespace ReportingMaintenanceIssue.Models.Dtos.IssueDto
{
    public class IssueListDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }

        public string CategoryName { get; set; }
        public string LocationName { get; set; }

        public DateTime CreatedAt { get; set; }

        // ✅✅ เพิ่มส่วนนี้ครับ (เพื่อให้หน้า Dashboard/List โชว์ชื่อช่างได้)
        public string? AssignedToName { get; set; }

        // 🚨🚨 สำคัญมาก! ต้องเพิ่มตัวนี้ ไม่งั้นหน้า Dashboard จะกรองงานไม่ได้ (ข้อมูลจะไม่ขึ้น)
        public string? AssignedToId { get; set; }

        // (Optional) ถ้าอยากโชว์แผนกในหน้า List ด้วย ก็เพิ่มบรรทัดนี้ครับ
        // public string? AssignedToDepartment { get; set; }
    }
}