using Alejandro.Datos;
using Alejandro.Logic;
using System;
using System.Windows.Forms;

namespace Alejandro.UI
{
    public partial class Form1 : Form
    {
        private readonly ProductoService _servicio;

        public Form1()
        {
            InitializeComponent();
            _servicio = new ProductoService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            var productos = _servicio.ObtenerProductos();
            dataGridView1.DataSource = productos;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var p = new Producto
            {
                IdProducto = txtId.Text,
                NombreProducto = txtNombre.Text,
                PrecioVenta = decimal.Parse(txtPrecio.Text),
                Cantidad = int.Parse(txtCantidad.Text)
            };
            _servicio.AgregarProducto(p);
            CargarProductos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            _servicio.EliminarProducto(txtId.Text);
            CargarProductos();
        }
    }
}
