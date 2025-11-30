using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Auth.Infrastructure.Data;

namespace Auth.Infrastructure
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            
            optionsBuilder.UseNpgsql("Host=212.60.21.215;Port=5432;Database=stell;Username=gen_user;Password=PiU)iyTU#61UTl");
            
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}