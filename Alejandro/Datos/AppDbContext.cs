using System.Data.Entity;


namespace Alejandro.Datos
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
            : base("name = InventarioDBEntities") // Debe coincidir con el nombre en App.config
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}