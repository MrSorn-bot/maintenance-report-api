using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Models;

namespace ReportingMaintenanceIssue.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext( DbContextOptions<ApplicationDbContext> options) : base(options) 
        {
        }
            

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Server=SORN\\SQLEXPRESS;Database=ReportIssue-Native;TrustServerCertificate=True;Trusted_Connection=True;");
        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }


    }
}
