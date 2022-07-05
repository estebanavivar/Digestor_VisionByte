using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;

using NationalInstruments;              //National instruments y NIDAQ
using ZedGraph;

using System.Threading;
using System.Diagnostics;

namespace Digestor_Suplente_y_Colon
{
    public struct Conexions
    {
        public List<ConexionUSB> conexionsUSB;
        public List<ConexionNI> conexionsNI;
        public List<BombaVaciadoCalibracion> bombasVaciado;
        public Conexions(List<ConexionUSB> ConexionsUSB, List<ConexionNI> ConexionsNI, List<BombaVaciadoCalibracion> BombasVaciado)
        {
            conexionsUSB = ConexionsUSB;
            conexionsNI = ConexionsNI;
            bombasVaciado = BombasVaciado;
        }
    }

    public struct ConexionUSB
    {
        public string name;
        public string serialNumber;
        public bool tipoControl;

        public ConexionUSB(string Name, string SerialNumber, bool TipoControl)
        {
            name = Name;
            serialNumber = SerialNumber;
            tipoControl = TipoControl;
        }
    }

    public struct ConexionNI
    {
        public string name;
        public bool simulacion;
        public int ni_device;
        public int port;
        public int line;

        public ConexionNI(string Name, bool Simulacion, int NI_DEVICE, int Port, int Line)
        {
            name = Name;
            simulacion = Simulacion;
            ni_device = NI_DEVICE;
            port = Port;
            line = Line;
        }
    }

    public struct BombaVaciadoCalibracion
    {
        public string name;
        public double mrpm;
        public double nrpm;
        public double mcaudal;
        public double ncaudal;

        public BombaVaciadoCalibracion(string Name, double Mrpm, double Nrpm, double Mcaudal, double Ncaudal)
        {
            name = Name;
            mrpm = Mrpm;
            nrpm = Nrpm;
            mcaudal = Mcaudal;
            ncaudal = Ncaudal;
        }
    }

    public struct Programa
    {
        public string title;
        // Lista de acciones
        public List<Action> actions;

        public Programa(string title_, List<Action> actions_)
        {
            title = title_;
            actions = actions_;
        }
    }

    public struct Action
    {
        public int ID;
        public int time;

        // Lista de acciones en cada accion ¿string?
        public List<Instruction> instructions;

        public Action(int id, int Time, List<Instruction> Instructions)
        {
            ID = id;
            time = Time;
            instructions = Instructions;
        }
    }

    public struct Instruction
    {
        public int ID;
        public string name;
        public string action;
        public string value;

        public Instruction(int id, string Name, string Action, string Value)
        {
            ID = id;
            name = Name;
            action = Action;
            value = Value;
        }
    }

    public class BombaVaciado : NIAO
    {
        public string Tipo = "Estomago";//O Intestino. Cambiaran los parámetros m y n de las rectas de calibración

        public int output_timing_ms = 1;                        //Duración activación salidas para threads de temporización
        public bool Estado;
        public string Modo;

        //Rectas de calibración para bomba vaciado estómago
        // Recta conversion de voltaje a rpm
        public double mrpm = 1.008;
        public double nrpm = -0.1208;
        // Recta conversion de rpm a caudal (cambio respecto original era voltaje a caudal)
        public double mcaudal = 0.9626;
        public double ncaudal = 0.0498;

        public double voltaje;
        public double rpm;
        public double caudal;

        Thread oThreadBombaVaciado;                                     //Thread de activación con retardo y timing
        NIDO Auto_Manual;//1 auto 0 manual
        NIDO Start_Stop;//1 start 0 stop  
        NIDO Sentido_Giro;//1 clockwise 0 anticlockwise

        public BombaVaciado(string Tipo_, string Nombre_, Boolean Simulacion_, int Device_, int ai_, NIDO Auto_Manual_, NIDO Start_Stop_, NIDO Sentido_Giro_)
            : base(Nombre_, Simulacion_, Device_, ai_)
        {
            Nombre = Nombre_;
            Simulacion = Simulacion_;
            Auto_Manual = Auto_Manual_;
            Start_Stop = Start_Stop_;
            Sentido_Giro = Sentido_Giro_;
            Estado = false;
            Modo = "Manual";
        }

        public BombaVaciado(string Tipo_, string Nombre_, Boolean Simulacion_, int Device_, int ai_, NIDO Auto_Manual_, NIDO Start_Stop_, NIDO Sentido_Giro_, double mrpm_, double nrpm_, double mcaudal_, double ncaudal_)
            : base(Nombre_, Simulacion_, Device_, ai_)
        {
            Nombre = Nombre_;
            Simulacion = Simulacion_;
            Auto_Manual = Auto_Manual_;
            Start_Stop = Start_Stop_;
            Sentido_Giro = Sentido_Giro_;
            Estado = false;
            Modo = "Manual";

            mcaudal = mcaudal_;
            ncaudal = ncaudal_;
            mrpm = mrpm_;
            nrpm = nrpm_;
        }

        public void SetVoltaje(double voltaje_)
        {
            Estado = true;
            voltaje = voltaje_;
            rpm = voltaje * mrpm + nrpm;
            caudal = rpm * mcaudal + ncaudal;            

            WriteAO(voltaje);
        }

        public void SetRPM(double rpm_)
        {
            Estado = true;
            rpm = rpm_;
            voltaje = (rpm - nrpm) / mrpm;
            caudal = rpm * mcaudal + ncaudal;

            if (rpm_ <= 0)
            {
                rpm = 0;
                voltaje = 0;
                caudal = 0;

            }

            WriteAO(voltaje);
        }

        public void Setcaudal(double caudal_)
        {
            Estado = true;
            caudal = caudal_;
            rpm = (caudal - ncaudal) / mcaudal;
            voltaje = (rpm - nrpm) / mrpm;

            if (caudal_ <= 0)
            {
                rpm = 0;
                voltaje = 0;
                caudal = 0;
            }

            WriteAO(voltaje);
        }

        public void Start()
        {
            Estado = true;
            //Enciende bomba vaciado
            Start_Stop.SetDO(false);
        }

        public void Stop()
        {
            //Apaga bomba vaciado
            Start_Stop.SetDO(true);
            Estado = false;
        }

        public void ModoManual()
        {
            //Bomba en modo manual
            Modo = "Manual";
            Auto_Manual.SetDO(false);
        }

        public void ModoAuto()
        {
            //Bomba en modo automático
            Modo = "Auto";
            Auto_Manual.SetDO(true);
        }

        public void SentidoClockWise()
        {
            Sentido_Giro.SetDO(true);
        }

        public void SentidoantiClockWise()
        {
            Sentido_Giro.SetDO(false);
        }

        public void Temporizar(int Temporizacion_ms_)
        {
            output_timing_ms = Temporizacion_ms_;
            oThreadBombaVaciado = new Thread(new ThreadStart(this.Activacion_Temporizar));
            oThreadBombaVaciado.Start();
        }

        public void StopTemporizar()
        {
            // Elimina el hilo de temporizción

            if (oThreadBombaVaciado != null)
            {
                oThreadBombaVaciado.Abort();
            }
            // Para la bomba
            Stop();

        }

        #region EVENTS
        public void Activacion_Temporizar()
        {
            try
            {
                //Enciende bomba vaciado
                Start();
                Console.WriteLine("{0} TEMPORIZANDO Temporizar2", Nombre);

                Estado = true;
                Thread.Sleep(output_timing_ms);
                //Apaga bomba vaciado
                Stop();

                Console.WriteLine("{0} FIN TEMPORIZACION", Nombre);
            }
            catch
            {
                Console.WriteLine("PROBLEMAS TEMPORIZAR {0}", this.Nombre);
            }

        }
        #endregion
    }

    public class CodeTimeChecker : IDisposable
    {
        public string Name;                       //Object Name
        Stopwatch MyStopWatch;                  //Stopwatch
        string ElapsedMilliseconds;             //Elapsed ms so far
        public List<string> ElapsedTimesList;   //List to store Acids

        public CodeTimeChecker(string Name_)
        {
            Name = Name_;
            MyStopWatch = new Stopwatch();       //Stopwatch instance
            ElapsedTimesList = new List<string>();  //List instance
        }

        /// <summary>
        /// Starts internal StopWatch
        /// </summary>
        public void Start()
        {
            MyStopWatch.Start();
        }
        /// <summary>
        /// Stops internal StopWatch
        /// </summary>
        public void Stop()
        {
            MyStopWatch.Stop();
        }
        /// <summary>
        /// Resets internal Stopwatch
        /// </summary>
        public void Reset()
        {
            MyStopWatch.Reset();
        }
        /// <summary>
        /// Gets current Elapsed time in ms
        /// </summary>
        /// <returns></returns>
        public string GetElapsedMilliseconds()
        {
            ElapsedMilliseconds = MyStopWatch.ElapsedMilliseconds.ToString();
            ElapsedTimesList.Add(ElapsedMilliseconds);
            return ElapsedMilliseconds;
        }
        /// <summary>
        /// Displays List of times
        /// </summary>
        public void DisplayList()
        {
            Console.WriteLine("TIMES {0}", Name);

            for (int i = 0; i < ElapsedTimesList.Count() - 1; i++)
            {
                Console.WriteLine(ElapsedTimesList.ElementAt(i));

            }
        }
        /// <summary>
        /// Stores times to file
        /// </summary>
        public void StoreTimesToFile()
        {
            string path;

            System.IO.Directory.CreateDirectory(Environment.CurrentDirectory + "\\" + this.Name);

            path = Environment.CurrentDirectory + "\\" + this.Name + "\\" + "Test " + DateTime.Now.ToString("M/d/yyyy").Replace("/", "_") + " " + DateTime.Now.ToString("HH:mm:ss tt").Replace(":", "_") + ".txt";


            try
            {
                DisplayList();

                StreamWriter writer = File.AppendText(path);

                for (int i = 0; i < ElapsedTimesList.Count() - 1; i++)
                {
                    writer.WriteLine(ElapsedTimesList.ElementAt(i));
                }

                writer.WriteLine();
                writer.Close();


            }
            catch
            {
                Console.WriteLine("Error");
            }

        }
        /// <summary>
        /// Disposes objects
        /// </summary>
        public void Dispose()
        {
            MyStopWatch = null;

        }

    }

    public class MyZedGraph
    {
        ZedGraphControl zgc;                        //Objeto gráfica
        public GraphPane myPane;                    //Objeto panel de gráfica
        public LineItem myCurve;                    //Objeto curva para ser dibujado en la gráfica
        public LineItem myReference;                //Objeto curva que hará de referencia o de límite;
        public string Title;                        //Título de la gráfica
        public string Xaxis;                        //Título del ejex de la gráfica
        public string Yaxis;                        //Título del ejey de la gráfica
        PointPairList list = new PointPairList();   //Lista de puntos almacenada. De momento no lo uso.


        public MyZedGraph(ZedGraphControl zgc_, string Title_, string Xaxis_, string Yaxis_)
        {
            Title = Title_;
            Xaxis = Xaxis_;
            Yaxis = Yaxis_;

            zgc = zgc_;

            myPane = zgc_.GraphPane;

            // Set the titles and axis labels
            myPane.Title.Text = Title;
            myPane.XAxis.Title.Text = Xaxis;
            myPane.YAxis.Title.Text = Yaxis;

            //Generate a blue curve with circle symbols, and "My Curve 2" in the legend
            myCurve = myPane.AddCurve(Title, list, Color.Blue, SymbolType.Circle);
            // Fill the area under the curve with a white-red gradient at 45 degrees
            myCurve.Line.Fill = new Fill(Color.White, Color.Red, 45F);
            // Make the symbols opaque by filling them with whiteGO
            myCurve.Symbol.Fill = new Fill(Color.White);
            // Fill the axis background with a color gradient
            myPane.Chart.Fill = new Fill(Color.White, Color.LightGoldenrodYellow, 45F);
            // Fill the pane background with a color gradient
            myPane.Fill = new Fill(Color.White, Color.FromArgb(220, 220, 255), 45F);
            // Calculate the Axis Scale Ranges
            zgc.AxisChange();
        }

        public void AddPoint(double x, double y)
        {
            list.Add(x, y);
            myCurve.AddPoint(x, y);

            #region REFRESCO DE GRÁFICA. SIN ESTO NO SE REFRESCA.
           
            zgc.AxisChange();
            zgc.Invalidate();

            #endregion


        }

        public void ClearCurve()
        {
            myCurve.Clear();

        }


    }
    
    public class ControlPHSerie
    {
        #region IDisposable fields

        // Pointer to an external unmanaged resource.
        private IntPtr handle;
        // Other managed resource this class uses.
        private Component component = new Component();
        // Track whether Dispose has been called.
        private bool disposed = false;

        #endregion

        #region FIELDS

        Thread ControlPHEstomagoThread;         //Thread con bucle de control de PH
        NIDO SalidaDigital;                     //Salida digital de control
        Portavo Phmetro;                   //Entrada analógica de sensor
        //Phmetro Phmetro;                   //Entrada analógica de sensor
        int Ts;                                 //Periodo de muestreo del control
        public double PHref;                           //Ph de referencia para el controle
        double PHinput;                         //Ph de lectura del Phmetro EntradaAnalogica
        public bool ControlActivo;              //Indica si hay que parar el control
        public bool ControlAcido;               //Control ácido(true) o básico (false)
        //public double PH;                       //úLtimo PH leido
       

        #endregion

        #region CONSTRUCTOR

        public ControlPHSerie(NIDO SalidaDigital_, Portavo Phmetro_, int Ts_, double PHref_, bool TipoControl)
        {
            ControlAcido = TipoControl;
            SalidaDigital = SalidaDigital_;
            Phmetro = Phmetro_;
            Ts = Ts_;
            PHref = PHref_;

            
        }

        #endregion

        #region METHODS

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
                ControlActivo = false;
                SalidaDigital.SetDO(false);
                ControlPHEstomagoThread.Abort();
                //ControlPHEstomagoThread.Suspend();
            }
            catch
            {
            }
        }

        private void ControlPHEstomagoImpl()
        {

            while (ControlActivo)
            {
                PHinput = Phmetro.PH;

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
                Thread.Sleep(Ts);
            }
        }

        #endregion

        #region SETTERS

        public void SetPH(double PHref_)
        {
            PHref = PHref_;
        }

        #endregion

        #region DISPOSABLE METHODS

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
        ~ControlPHSerie()
        {
            // Do not re-create Dispose clean-up code here.
            // Calling Dispose(false) is optimal in terms of
            // readability and maintainability.
            Dispose(false);
        }

        #endregion


    }

    public class ControlNivel
    {
        #region IDisposable fields

        // Pointer to an external unmanaged resource.
        private IntPtr handle;
        // Other managed resource this class uses.
        private Component component = new Component();
        // Track whether Dispose has been called.
        private bool disposed = false;

        #endregion

        #region FIELDS

        Thread ControlNivelThread;         //Thread con bucle de control de PH
        NIDO SalidaDigital;                     //Salida digital de control
        NIDI EntradaDigital;                    //Entrada digital de sensor
        int Ts;                                 //Periodo de muestreo del control
        bool EstadoNivel;                       //último estado de nivel
        public bool ControlActivo;                     //Indica si hay que parar el control
       

        #endregion

        #region CONSTRUCTOR

        public ControlNivel(NIDO SalidaDigital_, NIDI EntradaDigital_, int Ts_)
        {
            SalidaDigital = SalidaDigital_;                                             
            EntradaDigital=EntradaDigital_;
            Ts = Ts_;
           
        }

        #endregion

        #region METHODS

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
                ControlActivo = false;
                SalidaDigital.SetDO(false);
                ControlNivelThread.Abort();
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

        #endregion
        
        #region DISPOSABLE METHODS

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
        ~ControlNivel()
        {
            // Do not re-create Dispose clean-up code here.
            // Calling Dispose(false) is optimal in terms of
            // readability and maintainability.
            Dispose(false);
        }

        #endregion


    }

    class classLogger
    {

        static public System.IO.StreamWriter w;
        string pathainiaoutput;
        string NombreArchivo;
        string[] Cabecera;
        string FileName;
        string path;

        string[] Fields;

        public classLogger(string path_, string FileName_,string[] Fields_)
        {

            Fields = Fields_;

            string Fecha_txt = "_" + DateTime.Now.ToShortDateString().Replace("/", "") + "_" + DateTime.Now.ToLongTimeString().Replace(":", "") + ".txt";

            path = path_+"\\";

            FileName = FileName_ + Fecha_txt;


            Cabecera = new string[Fields.Length];


            for (int i = 0; i < Fields.Length; i++)
            {
                Cabecera[i] = Fields[i];
            }

            CreateFile();

        }

        public void CreateFile()
        {

            StreamWriter writer = File.CreateText(path + FileName);


            for (int i = 0; i < Fields.Length; i++)
            {
                writer.Write(Cabecera[i] + "\t");
                //w.Write(Cabecera[i] + "\t");
            }

            writer.WriteLine();

            writer.Close();
        }

        public void AppendLineaRegistro(string[] Registro)
        {
            try
            {
                StreamWriter writer = File.AppendText(path + FileName);

                for (int i = 0; i < Fields.Length; i++)
                {
                    writer.Write(Registro[i] + "\t");
                    //w.Write(Registro[i] + "\t");
                }
                writer.WriteLine();

                writer.Close();
                
                //writer.WriteLine("{0}" + "\t" + "{1}" + "\t" + "{2}" + "\t" + "{3}" + "\t" + "{4}" + "\t" + "{5}" + "\t" + "{6}" + "\t" + "{7}" + "\t", Tanque.Temperatura, Tanque.EstadoAspa, Convert.ToByte(Tanque.TermicoAspaESTADO), Convert.ToByte(Tanque.PIDON), Tanque.EstadoEV, DateTime.Now.ToLongTimeString(), BombaVaciadoH1H4.Estado, BombaVaciadoH5H6.Estado);
                //writer.Close();
            }
            catch
            {
                Console.WriteLine("Error");
            }
        }
        
        public void Close()
        {
            w.Close();
        }

        public void KillStreamWriter()
        {
            w.Dispose();
        }


        public void AppendCabecera(string[] Cabecera)
        {

            //w = File.AppendText(pathainiaoutput);

            w.WriteLine(Cabecera[0] + "\t" + Cabecera[1] + "\t" + Cabecera[2] + "\t" + Cabecera[3] + "\t" + Cabecera[4] + "\t" + Cabecera[5] + "\t" + Cabecera[6] + "\t" + Cabecera[7] + "\t" + Cabecera[8] + "\t" + Cabecera[9] + "\t" + Cabecera[10] + "\t");
            w.Flush();
        }

    }
}
