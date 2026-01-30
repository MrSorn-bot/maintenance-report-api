using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models
{
    public class Location
    {
        [Key]
        public int Id { get; set; }

        // ชื่อสถานที่หลัก (Dropdown ให้เลือก)
        [Required]
        public string Name { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }


    }
}
