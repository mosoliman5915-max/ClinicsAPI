using ClinicsAPI.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicsAPI.Contexts
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base (options)
                {

                    
                }

        public DbSet<Clinic> Clinics { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly .GetExecutingAssembly()); 

        }
    }
    

    
}
