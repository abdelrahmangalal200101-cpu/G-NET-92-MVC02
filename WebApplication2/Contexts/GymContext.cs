using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Enteties;

namespace WebApplication2.Contexts
{
    public class GymDbContext : DbContext
    {

        public GymDbContext(DbContextOptions options):base(options) 
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
    }
}