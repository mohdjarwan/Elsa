using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ElsaServer.context
{
    public class ElsaDbContextFactory : IDesignTimeDbContextFactory<ElsaDbContext>
    {
        public ElsaDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ElsaDbContext>();

            // استخدم نفس الـ connection string كما في Program.cs
            optionsBuilder.UseSqlServer("Server=YOUR_SERVER_NAME;Database=ElsaDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True;");

            return new ElsaDbContext(optionsBuilder.Options);
        }
    }
}
