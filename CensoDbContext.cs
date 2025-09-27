using Microsoft.EntityFrameworkCore;
using WebApi.Entities;

namespace WebApi
{
    public class CensoDbContext : DbContext
    {
        public DbSet<Persona> Persona { get; set; }

        public CensoDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Persona>().ToTable("Persona").HasKey(p => new { p.PersonaId });
        }
    }
}