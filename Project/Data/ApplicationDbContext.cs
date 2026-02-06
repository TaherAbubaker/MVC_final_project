using Microsoft.EntityFrameworkCore;

namespace Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=MVC;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
