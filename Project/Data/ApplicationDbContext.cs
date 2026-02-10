using Microsoft.EntityFrameworkCore;

namespace Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            //database for production
            optionsBuilder.UseSqlServer("Server=db40457.public.databaseasp.net; Database=db40457; User Id=db40457; Password=nL!9J-2wk6K_; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;");

            // database for dev
            optionsBuilder.UseSqlServer("Server=.;Database=MVC;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
