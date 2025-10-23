using Microsoft.EntityFrameworkCore;
using T2_Aguilar_Sebastian.Models; // Importa tu modelo Distribuidor

namespace T2_Aguilar_Sebastian.Data
{
    // Hereda de DbContext
    public class AppDbContext : DbContext
    {
        // Este constructor es necesario para la inyección de dependencias
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Mapea tu modelo a una tabla que se llamará "Distribuidores"
        public DbSet<Distribuidor> Distribuidores { get; set; }
    }
}