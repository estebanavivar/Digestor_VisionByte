using System;
using System.ComponentModel;
using System.Threading;

namespace Digestor_Suplente_y_Colon
{
    public class LevelController
    {
        private Thread ControlNivelThread;         //Thread con bucle de control de PH
        private NIDO SalidaDigital;                 //Salida digital de control
        private NIDI EntradaDigital;                    //Entrada digital de sensor
        private int Ts;                                 //Periodo de muestreo del control
        bool EstadoNivel;                       //último estado de nivel
        private bool ControlActivo;                     //Indica si hay que parar el control

        // Pointer to an external unmanaged resource.
        private IntPtr handle;
        // Other managed resource this class uses.
        private Component component = new Component();
        // Track whether Dispose has been called.
        private bool disposed = false;

        public LevelController(NIDO SalidaDigital_, NIDI EntradaDigital_, int Ts_)
        {
            SalidaDigital = SalidaDigital_;
            EntradaDigital = EntradaDigital_;
            Ts = Ts_;
        }

        public void Start()
        {
            try
            {
                ControlActivo = true;
                ControlNivelThread = new Thread(new ThreadStart(this.ControlNivelImpl));
                ControlNivelThread.Start();
            }
            catch
            {

            }
        }

        public void Stop()
        {
            try
            {
                if (ControlNivelThread != null)
                {
                    ControlActivo = false;
                    SalidaDigital.SetDO(false);
                    ControlNivelThread.Abort();
                }
            }
            catch
            {
            }
        }

        private void ControlNivelImpl()
        {
            while (ControlActivo)
            {
                EstadoNivel = EntradaDigital.GetDI();

                if (EstadoNivel)
                {
                    SalidaDigital.SetDO(true);
                }
                else
                {
                    SalidaDigital.SetDO(false);
                }

                Thread.Sleep(Ts);
            }
        }

        public void Dispose()
        {
            Dispose(true);
            // This object will be cleaned up by the Dispose method.
            // Therefore, you should call GC.SupressFinalize to
            // take this object off the finalization queue 
            // and prevent finalization code for this object
            // from executing a second time.
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            // Check to see if Dispose has already been called.
            if (!this.disposed)
            {
                // If disposing equals true, dispose all managed 
                // and unmanaged resources.
                if (disposing)
                {
                    // Dispose managed resources.
                    component.Dispose();
                }

                // Call the appropriate methods to clean up 
                // unmanaged resources here.
                // If disposing is false, 
                // only the following code is executed.
                CloseHandle(handle);
                handle = IntPtr.Zero;
            }
            disposed = true;
        }

        // Use interop to call the method necessary  
        // to clean up the unmanaged resource.
        [System.Runtime.InteropServices.DllImport("Kernel32")]
        private extern static bool CloseHandle(IntPtr handle);

        // Use C# destructor syntax for finalization code.
        // This destructor will run only if the Dispose method 
        // does not get called.
        // It gives your base class the opportunity to finalize.
        // Do not provide destructors in types derived from this class.
        ~LevelController()
        {
            // Do not re-create Dispose clean-up code here.
            // Calling Dispose(false) is optimal in terms of
            // readability and maintainability.
            Dispose(false);
        }
    }
}
