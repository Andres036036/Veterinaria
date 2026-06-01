using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Mascotum> Mascota { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Mascotum>()
                .HasKey(x => x.IdMascota);

            modelBuilder.Entity<Mascotum>()
                .Ignore(x => x.Cita);

            modelBuilder.Entity<Mascotum>()
                .Ignore(x => x.DueñoNavigation);

            modelBuilder.Entity<Mascotum>()
                .Ignore(x => x.HistoriaClinicas);

            base.OnModelCreating(modelBuilder);
        }
    }
}