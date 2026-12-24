using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Entities;

namespace MyApp.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CountryEntity> Countries { get; set; }
        public DbSet<CityEntity> Cities { get; set; }
        public DbSet<StateEntity> States { get; set; }
        //public DbSet<EmployeeEntity> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CountryEntity>().ToTable("tbl_Country");
            modelBuilder.Entity<CityEntity>().ToTable("tbl_City");
            modelBuilder.Entity<StateEntity>().ToTable("tbl_State");
            //modelBuilder.Entity<EmployeeEntity>().ToTable("tbl_Employee");

            modelBuilder.Entity<StateEntity>().HasOne(s => s.Country).WithMany(c => c.States).HasForeignKey(s => s.Con_Id).HasPrincipalKey(c => c.Id);
        }
    }
}