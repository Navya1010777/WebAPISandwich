using Microsoft.EntityFrameworkCore;

namespace WebAPISandwich.Models
{
    public class SandwichContext : DbContext
    {
        public SandwichContext(DbContextOptions<SandwichContext> options) : base(options) { } 
       // static string connectionString = @"Data Source=IBM-8MT3SB4\SQLEXPRESS;Initial Catalog=SandwichDB;TrustServerCertificate= True; Integrated Security=True";
        public DbSet<Sandwich> Sandwiches { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            //optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
