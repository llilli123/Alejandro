using System;
using System.Windows.Forms;

namespace Alejandro.UI
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Aquí se llama el formulario principal de la capa UI
            Application.Run(new Form1());
        }
    }
}
