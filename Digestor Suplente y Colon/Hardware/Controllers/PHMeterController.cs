using System;
using System.ComponentModel;
using System.Threading;

namespace Digestor_Suplente_y_Colon
{
    public class PHMeterController
    {
        // Pointer to an external unmanaged resource.
        private IntPtr handle;
        // Other managed resource this class uses.
        private Component component = new Component();
        // Track whether Dispose has been called.
        private bool disposed = false;


        Thread ControlPHEstomagoThread;         //Thread con bucle de control de PH
        NIDO SalidaDigital;                     //Salida digital de control
        PortavoDevice Phmetro;                   //Entrada analógica de sensor
        //Phmetro Phmetro;                   //Entrada analógica de sensor
        int Ts;                                 //Periodo de muestreo del control
        public double PHref;                           //Ph de referencia para el controle
        double PHinput;                         //Ph de lectura del Phmetro EntradaAnalogica
        public bool ControlActivo;              //Indica si hay que parar el control
        public bool ControlAcido;               //Control ácido(true) o básico (false)
                                                //public double PH;                       //úLtimo PH leido

        public PHMeterController(NIDO SalidaDigital_, PortavoDevice Phmetro_, int Ts_, double PHref_, bool TipoControl)
        {
            ControlAcido = TipoControl;
            SalidaDigital = SalidaDigital_;
            Phmetro = Phmetro_;
            Ts = Ts_;
            PHref = PHref_;


        }


        public void Start()
        {
            try
            {
                ControlPHEstomagoThread = new Thread(new ThreadStart(this.ControlPHEstomagoImpl));
                ControlActivo = true;
                ControlPHEstomagoThread.Start();
            }
            catch
            {
            }
        }

        public void Stop()
        {
            try
            {
                if (ControlPHEstomagoThread != null)
                {
                    ControlActivo = false;
                    SalidaDigital.SetDO(false);
                    ControlPHEstomagoThread.Abort();
                }
            }
            catch
            {
            }
        }

        private void ControlPHEstomagoImpl()
        {

            while (ControlActivo)
            {
                try
                {
                    double PHinput = Phmetro.PH;
                    if (0 <= PHinput && PHinput <= 14)
                    {
                        if (ControlAcido)
                        {
                            if (PHref < PHinput)
                            {
                                SalidaDigital.SetDO(true);      //Abrimos válvula de HCl para bajar PH
                            }
                            else
                            {
                                SalidaDigital.SetDO(false);     //Cerramos válvula de HCl para que suba el PH
                            }
                            //Console.WriteLine("Control PH Estomago Ts={0} Estado={1} PHref={2} Phinput={3}", Ts, SalidaDigital.GetDO(),PHref,PHinput);
                        }
                        else
                        {
                            if (PHref > PHinput)
                            {
                                SalidaDigital.SetDO(true);      //Abrimos válvula de NaOH para subir PH
                            }
                            else
                            {
                                SalidaDigital.SetDO(false);     //Cerramos válvula de NaOH para que bajar el PH
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Phmetro.LogToDevice(e.Message);
                }
                finally
                {
                    Thread.Sleep(Ts);
                }   
            }
        }

        public void SetPH(double PHref_)
        {
            PHref = PHref_;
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
        private extern static Boolean CloseHandle(IntPtr handle);

        // Use C# destructor syntax for finalization code.
        // This destructor will run only if the Dispose method 
        // does not get called.
        // It gives your base class the opportunity to finalize.
        // Do not provide destructors in types derived from this class.
        ~PHMeterController()
        {
            // Do not re-create Dispose clean-up code here.
            // Calling Dispose(false) is optimal in terms of
            // readability and maintainability.
            Dispose(false);
        }
    }
}
