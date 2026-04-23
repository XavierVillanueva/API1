using Microsoft.EntityFrameworkCore;
using API1.Models;

namespace API1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Tabla1> Tabla1 { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tabla1>().HasData(
                new Tabla1 { Id = 1, Nombre = "Primero" },
                new Tabla1 { Id = 2, Nombre = "Segundo" },
                new Tabla1 { Id = 3, Nombre = "Tercero" }
            );
        }
    }
}