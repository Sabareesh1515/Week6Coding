using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DeptApi.Data
{
    public class DeptDbContextFactory : IDesignTimeDbContextFactory<DeptDbContext>
    {
        public DeptDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DeptDbContext>();
            optionsBuilder.UseSqlServer("Server=.;Database=DeptDb;Trusted_Connection=True;TrustServerCertificate=True;");
            return new DeptDbContext(optionsBuilder.Options);
        }
    }
}
