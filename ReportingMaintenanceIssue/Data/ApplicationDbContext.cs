using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ReportingMaintenanceIssue.Models;

namespace ReportingMaintenanceIssue.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);

        //    optionsBuilder.UseSqlServer("Server=SORN\\SQLEXPRESS;Database=ReportIssue-Native;TrustServerCertificate=True;Trusted_Connection=True;");
        //}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Server=10.103.0.17,1433;Database=ReportIssue-Native;Trusted_Connection=false;MultipleActiveResultSets=true;TrustServerCertificate=True;User Id=student;Password=Pass@sql;Encrypt=false;");

        }



        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Issue> Issues { get; set; }
        public DbSet<IssueCategory> IssueCategories { get; set; }
        public DbSet<IssueUpdate> IssueUpdates { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<TechnicianProfile> TechnicianProfiles { get; set; }

        // *** เพิ่มส่วนนี้ครับ ***
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -----------------------------------------------------------
            // แก้ปัญหา Multiple Cascade Paths
            // โดยการเปลี่ยนจาก Cascade (ลบตาม) เป็น Restrict (ห้ามลบถ้ามีข้อมูลใช้งานอยู่)
            // -----------------------------------------------------------

            // 1. ความสัมพันธ์ Issue -> User (คนแจ้ง)
            modelBuilder.Entity<Issue>()
                .HasOne(i => i.User)
                .WithMany()
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Restrict); // ห้ามลบ User ถ้าเขายังมีใบงานค้างอยู่

            // 2. ความสัมพันธ์ Issue -> User (ช่างที่รับผิดชอบ)
            modelBuilder.Entity<Issue>()
                .HasOne(i => i.AssignedTo)
                .WithMany()
                .HasForeignKey(i => i.AssignedToId)
                .OnDelete(DeleteBehavior.Restrict); // ห้ามลบช่าง ถ้าเขายังมีงานที่รับผิดชอบ

            // 3. ความสัมพันธ์ IssueUpdate -> User (ช่างที่อัปเดตงาน)
            modelBuilder.Entity<IssueUpdate>()
                .HasOne(u => u.Technician)
                .WithMany()
                .HasForeignKey(u => u.TechnicianId)
                .OnDelete(DeleteBehavior.Restrict); // ห้ามลบช่าง ถ้าเขามีประวัติการอัปเดตงาน

            // 4. ความสัมพันธ์ Rating -> User (คนให้คะแนน)
            modelBuilder.Entity<Rating>()
               .HasOne(r => r.User)
               .WithMany()
               .HasForeignKey(r => r.UserId)
               .OnDelete(DeleteBehavior.Restrict);
        }



    }
}
