using G_Net_34_MVC01.Models;
using Microsoft.EntityFrameworkCore;

namespace G_Net_34_MVC01.DbContexts
{

    public class GYMDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer($"Server=.;DataBase=G_Net_34_MVC01;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<plan> Plan { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<plan>(new Configurations.PlanConfigurations());
        }
    }
}
