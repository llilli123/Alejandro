
using Alejandro.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Alejandro.Logic
{
    public class ProductoService
    {
        public List<Producto> ObtenerProductos()
        {
            using (var db = new AppDbContext())
            {
                return db.Productos.ToList();
            }
        }

        public void AgregarProducto(Producto p)
        {
            using (var db = new AppDbContext())
            {
                db.Productos.Add(p);
                db.SaveChanges();
            }
        }

        public void EliminarProducto(string id)
        {
            using (var db = new AppDbContext())
            {
                var prod = db.Productos.Find(id);
                if (prod != null)
                {
                    db.Productos.Remove(prod);
                    db.SaveChanges();
                }
            }
        }
    }
}
