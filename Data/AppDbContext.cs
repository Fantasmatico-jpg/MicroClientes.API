using Microsoft.EntityFrameworkCore;
using MicroClientes.API.Models;

namespace MicroClientes.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<DireccionCliente> DireccionesCliente { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DireccionCliente>()
                .HasOne(d => d.Cliente)
                .WithMany(c => c.Direcciones)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}