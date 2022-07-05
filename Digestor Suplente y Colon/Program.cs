using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Digestor_Suplente_y_Colon
{
    class Program
    {
        //Usamos este dll import
        [System.Runtime.InteropServices.DllImport("user32.dll")]

        //Declaramos funcion externa de la ventana de consola
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        //Definimos constantes para:
        private const int SW_MINIMIZE = 6;                                  //Minimizar consola
        private const int SW_MAXIMIZE = 3;                                  //Maximizar consola
        private const int SW_RESTORE = 9;                                   //Restaurar consola

        //static void Main(string[] args)
        //{
        //    IntPtr winHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;

        //    Thread.Sleep(1000);
        //    ShowWindow(winHandle, SW_MINIMIZE);                             //Minimiza consola
        //    Application.Run(new frmSeleccion());                            //Carga frmTestColon

        //}

        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            IntPtr winHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;

            Thread.Sleep(1000);
            ShowWindow(winHandle, SW_MINIMIZE);                             //Minimiza consola

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmDigestoryColonNew());
        }
    }
}
