namespace ReportingMaintenanceIssue.utility
{
    public static class SD
    {
        // =========================
        // File / Image
        // =========================
        public const string TProfileImgPath = "/images/TechnicianProfile";
        public const string IssueImgPath = "/images/Issue";

        // =========================
        // Roles
        // =========================
        public const string Role_Admin = "admin";
        public const string Role_Engineer = "engineer"; // หรือ Technician ตามที่คุยกัน
        public const string Role_Personnel = "personnel";

        // =========================
        // Issue Status (สถานะใบงาน)
        // =========================
        public const string Status_Pending = "Pending";        // รอการตรวจสอบ
        public const string Status_Assigned = "Assigned";      // มอบหมายงานแล้ว
        public const string Status_InProgress = "InProgress";  // กำลังซ่อม
        public const string Status_Completed = "Completed";    // ซ่อมเสร็จ
        public const string Status_Cancelled = "Cancelled";    // ยกเลิก
        public const string Status_Rejected = "Rejected";      // ปฏิเสธงาน

        public static readonly HashSet<string> IssueStatuses = new()
             {
               Status_Pending,
               Status_Assigned,
               Status_InProgress,
               Status_Completed,
               Status_Cancelled,
               Status_Rejected
             };


        // =========================
        // Technician Status (สถานะช่าง) *** เพิ่มส่วนนี้ครับ ***
        // =========================
        public const string TechStatus_Available = "Available"; // ว่าง / พร้อมรับงาน 🟢
        public const string TechStatus_Busy = "Busy";           // ติดงาน / กำลังปฏิบัติหน้าที่ 🔴
        public const string TechStatus_OffDuty = "OffDuty";     // ออกเวร / เลิกงานแล้ว ⚪
        public const string TechStatus_OnLeave = "OnLeave";     // ลาป่วย / ลากิจ 🟡
    }
}