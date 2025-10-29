using System; // Tipos base del lenguaje (atributos, excepciones, etc.)
using System.Windows.Forms; // Infraestructura de Windows Forms (aplicación y controles de UI)

namespace ClinicaColas
{
    internal static class Program
    {
        // Punto de entrada de la aplicación WinForms
        [STAThread]
        private static void Main()
        {
            // Estilos visuales y configuración de renderizado de texto
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Iniciar el formulario principal
            Application.Run(new Form1());
        }
    }
}
