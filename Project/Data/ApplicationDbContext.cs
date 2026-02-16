using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            //database for production
            optionsBuilder.UseSqlServer("Server=db41275.public.databaseasp.net; Database=db41275; User Id=db41275; Password=Ln4_?Dp2j6B=; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;");

            // database for dev
            //optionsBuilder.UseSqlServer("Server=.;Database=MVC;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
