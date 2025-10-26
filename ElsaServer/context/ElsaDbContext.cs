using Elsa.Persistence.EntityFramework.Core;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Tls;

namespace ElsaServer.context
{
    public class ElsaDbContext : ElsaContext
    {
        public ElsaDbContext(DbContextOptions<ElsaDbContext> options)
            : base(options)
        {
        }
    }
}