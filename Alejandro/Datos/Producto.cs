using System.ComponentModel.DataAnnotations;

namespace Alejandro.Datos
{
    public class Producto
    {
        [Key]
        public string IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Cantidad { get; set; }
    }
}
