using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

using NationalInstruments;              //National instruments y NIDAQ
using ZedGraph;

using System.Threading;
using System.Diagnostics;

namespace Digestor_Suplente_y_Colon
{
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

    public static class ConfiguracionDigestorSuplente
    {

        public static int NI_DEVICE;                               //Número de device de National Instruments      
        public static int BAUDRATE;                                //Baudrate de los phmetros serie
        public static string COM_PHMETRO_ESTOMAGO;                 //COM port del phmetro del estómago
        public static string COM_PHMETRO_INTESTINO;                //COM port del phmetro del intestino 
        public static int T;                                       //Periodo de muestreo del digestor suplente
        public static double PHE0;                                 //PH curva de referencia estomago
        public static double PHE1;                                 //PH curva de referencia estomago
        public static double PHE2;                                 //PH curva de referencia estomago
        public static double PHE3;                                 //PH curva de referencia estomago
        public static double PHE4;                                 //PH curva de referencia estomago
        public static double PHE5;                                 //PH curva de referencia estomago
        public static double PHE6;                                 //PH curva de referencia estomago
        public static double PHI;                                  //PH ref intestino
        public static int TEMPORIZAR_BombaCultivo;                 //Tiempo de temporización en ms
        public static int TEMPORIZAR_BombaTrasvaseE_I;             //Tiempo de temporización en ms
        public static int TEMPORIZAR_BombaPancreatinaIntestino;    //Tiempo de temporización en ms
        public static bool TIPO_CONTROL_PH_ESTOMAGO;               //Control con ácido(true) o base(false) del ph del estómago
        public static bool TIPO_CONTROL_PH_INTESTINO;              //Control con ácido(true) o base(false) del ph del intestino
        public static double PHE;                                  //Referencia actual de PHE
        public static int t_Accion1;
        public static int t_Accion2;
        public static int t_Accion3;
        public static int t_Accion4;
        public static int t_Accion5;
        public static int t_Accion6;
        public static int t_Accion7;
        public static int t_Accion8;
        public static int TEMPORIZAR_BombaPepsina;

        public static void GetConfiguracion(string configuracion_)
        {
            //Habrá que modificar este método para que le entre DigestorSuplente o DigestorSuplenteNiño

            string DigestorSuplenteSection = configuracion_;

            NI_DEVICE = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["NI_DEVICE"].ToString());                                                         //NATIONAL INSTRUMENTS DEVICE
            BAUDRATE = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["BAUDRATE"].ToString());                                                           //BAUD RATE SERIAL PORT
            COM_PHMETRO_ESTOMAGO = ((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["COM_PHMETRO_ESTOMAGO"].ToString();                                                    //COM PORT PHMETRO ESTÓMAGO
            COM_PHMETRO_INTESTINO = ((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["COM_PHMETRO_INTESTINO"].ToString();                                                  //COM PORT PHMETRO INTESTINO
            T = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["T"].ToString());                                                                         //Periodo de muestreo Digestor Suplente
            PHE0 = double.Parse(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["PHE0"].ToString(), System.Globalization.CultureInfo.InvariantCulture);                   //Ph curva referencia
            PHE1 = double.Parse(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["PHE1"].ToString(), System.Globalization.CultureInfo.InvariantCulture);                   //Ph curva referencia
            PHE2 = double.Parse(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["PHE2"].ToString(), System.Globalization.CultureInfo.InvariantCulture);                   //Ph curva referencia
            PHE3 = double.Parse(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["PHE3"].ToString(), System.Globalization.CultureInfo.InvariantCulture);                   //Ph curva referencia
            PHE4 = double.Parse(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["PHE4"].ToString(), System.Globalization.CultureInfo.InvariantCulture);                   //Ph curva referencia
            PHE5 = double.Parse(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["PHE5"].ToString(), System.Globalization.CultureInfo.InvariantCulture);                   //Ph curva referencia
            PHE6 = double.Parse(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["PHE6"].ToString(), System.Globalization.CultureInfo.InvariantCulture);                   //Ph curva referencia
            PHI = double.Parse(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["PHI"].ToString(), System.Globalization.CultureInfo.InvariantCulture);                   //Ph ref intestino
            TEMPORIZAR_BombaCultivo = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["TEMPORIZAR_BombaCultivo"].ToString());                               //Temporización en ms
            TEMPORIZAR_BombaTrasvaseE_I = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["TEMPORIZAR_BombaTrasvaseE_I"].ToString());                       //Temporización en ms
            TEMPORIZAR_BombaPancreatinaIntestino = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["TEMPORIZAR_BombaPancreatinaIntestino"].ToString());     //Temporización en ms
            TIPO_CONTROL_PH_ESTOMAGO = Convert.ToBoolean(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["TIPO_CONTROL_PH_ESTOMAGO"].ToString());                               //Temporización en ms
            TIPO_CONTROL_PH_INTESTINO = Convert.ToBoolean(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["TIPO_CONTROL_PH_INTESTINO"].ToString());                               //Temporización en ms
            PHE = double.Parse(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["PHE"].ToString(), System.Globalization.CultureInfo.InvariantCulture);                   //Ph ref intestino
            t_Accion1 = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["t_Accion1"].ToString());                                                         //NATIONAL INSTRUMENTS DEVICE
            t_Accion2 = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["t_Accion2"].ToString());
            t_Accion3 = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["t_Accion3"].ToString());
            t_Accion4 = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["t_Accion4"].ToString());
            t_Accion5 = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["t_Accion5"].ToString());
            t_Accion6 = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["t_Accion6"].ToString());
            t_Accion7 = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["t_Accion7"].ToString());
            t_Accion8 = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(DigestorSuplenteSection))["t_Accion8"].ToString());  

            Console.WriteLine();

         
        }

        public static void SetConfiguracion()
        {
            //Escribe configuración en el app.config

        }


    }

    public static class ConfiguracionColon
    {

        public static int NI_DEVICE;                //National instruments device number
        public static int BAUDRATE;                 //Baudarate de los Phmetros serie
        public static string COM_PHMETRO0;          //COM PORT del PHmetro del tanque 0
        public static string COM_PHMETRO1;          //COM PORT del Phmetro del tanque 1
        public static string COM_PHMETRO2;          //COM PORT del Phmetro del tanque 2
        public static int T;                        //Periodo de muestreo del Colon
        public static int TEMPORIZAR_BombaEntrada;  //Temporización en ms de la BombaEntrada al Colon
        public static double PHC0;                  //Ph ref tanque0 Colon ascendente
        public static double PHC1;                  //Ph ref tanque1 Colon transversal
        public static double PHC2;                  //Phref tanque2 Colon descendente
        public static int REPETICION_MINUTOS;             //Periodo de repeticion de ciclo en minutos

        public static void GetConfiguracion()
        {
            string ColonSection = "Colon";

            NI_DEVICE = Convert.ToInt16(((Hashtable)ConfigurationManager.GetSection(ColonSection))["NI_DEVICE"].ToString());                                         //NATIONAL INSTRUMENTS DEVICE
            BAUDRATE = Convert.ToInt16(((Hashtable)ConfigurationManager.GetSection(ColonSection))["BAUDRATE"].ToString());                                           //BAUD RATE SERIAL PORT
            COM_PHMETRO0 = ((Hashtable)ConfigurationManager.GetSection(ColonSection))["COM_PHMETRO0"].ToString();                                                    //COM PORT PHMETRO0
            COM_PHMETRO1 = ((Hashtable)ConfigurationManager.GetSection(ColonSection))["COM_PHMETRO1"].ToString();                                                    //COM PORT PHMETRO1
            COM_PHMETRO2 = ((Hashtable)ConfigurationManager.GetSection(ColonSection))["COM_PHMETRO2"].ToString();                                                    //COM PORT PHMETRO2
            T = Convert.ToInt16(((Hashtable)ConfigurationManager.GetSection(ColonSection))["T"].ToString());                                                         //Periodo de muestreo
            PHC0 = double.Parse(((Hashtable)ConfigurationManager.GetSection(ColonSection))["PHC0"].ToString(), System.Globalization.CultureInfo.InvariantCulture);   //Ph referencia tanque0 colon ascendente
            PHC1 = double.Parse(((Hashtable)ConfigurationManager.GetSection(ColonSection))["PHC1"].ToString(), System.Globalization.CultureInfo.InvariantCulture);   //Ph referencia tanque1 colon transversal
            PHC2 = double.Parse(((Hashtable)ConfigurationManager.GetSection(ColonSection))["PHC2"].ToString(), System.Globalization.CultureInfo.InvariantCulture);   //Ph referencia tanque2 colon descendente
            TEMPORIZAR_BombaEntrada = Convert.ToInt32(((Hashtable)ConfigurationManager.GetSection(ColonSection))["TEMPORIZAR_BombaEntrada"].ToString());             //Temporización en ms bomba entrada colon
            REPETICION_MINUTOS = Convert.ToInt16(((Hashtable)ConfigurationManager.GetSection(ColonSection))["REPETICION_MINUTOS"].ToString());         //Periodo de repeticion de ciclo en minutos

            Console.WriteLine();
        }

        public static void SetConfiguracion()
        {

            //string appPath = System.IO.Path.GetDirectoryName(Reflection.Assembly.GetExecutingAssembly().Location);
            //string configFile = System.IO.Path.Combine(appPath, "App.config");
            //ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
            //configFileMap.ExeConfigFilename = configFile; 
            //System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);

            //config.AppSettings.Settings["BAUDRATE"].Value = "9601";
            //config.Save();


            //Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            //configuration.AppSettings.Settings[key].Value = value;
            //configuration.Save();

            //ConfigurationManager.RefreshSection("appSettings");

            // Modify
            //Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            //config.AppSettings.Settings["Colon"].Value = "Colon2";
            //config.Save(ConfigurationSaveMode.Full);

           
            //// Add
            //config.AppSettings.Settings.Add("modifDate", DateTime.Now.ToLongTimeString() + " ");
            //config.AppSettings.Settings.Add("modifDate2", DateTime.Now.ToLongTimeString() + " ");
            //config.Save(ConfigurationSaveMode.Full);
            //// Remove
            //config.AppSettings.Settings.Remove("modifDate2");
            //config.Save(ConfigurationSaveMode.Full);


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
        Phmetro Phmetro;                   //Entrada analógica de sensor
        int Ts;                                 //Periodo de muestreo del control
        double PHref;                           //Ph de referencia para el controle
        double PHinput;                         //Ph de lectura del Phmetro EntradaAnalogica
        public bool ControlActivo;              //Indica si hay que parar el control
        public bool ControlAcido;               //Control ácido(true) o básico (false)
        //public double PH;                       //úLtimo PH leido
       

        #endregion

        #region CONSTRUCTOR

        public ControlPHSerie(NIDO SalidaDigital_, Phmetro Phmetro_, int Ts_, double PHref_, bool TipoControl)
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

    class classLogger2
    {

        static public System.IO.StreamWriter w;
        string pathainiaoutput;
        string NombreArchivo;
        public string[] Cabecera;
        public int index;//Número de appends que se hacen

        string[] Fields;

        public classLogger2(string path, string FileName, string[] Fields_)
        {

            Fields = Fields_;

            index = 0;//Reset index

            //Crear carpeta Almendra o la que haga falta si se quieren añadir modelos
            w = new System.IO.StreamWriter(path + "\\" + FileName + "_" + DateTime.Now.ToShortDateString().Replace("/", "") + "_" + DateTime.Now.ToLongTimeString().Replace(":", "") + ".txt");
            pathainiaoutput = path;
            NombreArchivo = FileName;

            //array int[] numbers = new int[5];
            //Console.WriteLine("PHE  QE  áci pep LEI VEI LED VED");
            //Console.WriteLine("PHI  QI  bas bil pan ele LII VII LID VID");

            Cabecera = new string[Fields.Length];


            for (int i = 0; i < Fields.Length; i++)
            {
                Cabecera[i] = Fields[i];
            }

            AppendCabecera();

        }

        public void KillStreamWriter()
        {
            w.Dispose();

        }

        public void AppendLineaRegistro(string[] Registro)
        {
            for (int i = 0; i < Fields.Length; i++)
            {
                w.Write(Registro[i] + "\t");
            }
            w.WriteLine();
            w.Flush();

        }

        public void AppendCabecera()
        {

            for (int i = 0; i < Fields.Length; i++)
            {
                w.Write(Cabecera[i] + "\t");
            }
            w.WriteLine();
            w.Flush();
 
        }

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
            //w.WriteLine();
            //w.Flush();



            //Cabecera = new string[8];


            //Cabecera[0] = "TEMP";
            //Cabecera[1] = "ASPAS";
            //Cabecera[2] = "TERMICO";
            //Cabecera[3] = "PID";
            //Cabecera[4] = "EV";
            //Cabecera[5] = "HORA";
            //Cabecera[6] = "BOMBAH1H4";
            //Cabecera[7] = "BOMBAH5H6";

            //writer.WriteLine(Cabecera[0] + "\t" + Cabecera[1] + "\t" + Cabecera[2] + "\t" + Cabecera[3] + "\t" + Cabecera[4] + "\t" + Cabecera[5] + "\t" + Cabecera[6] + "\t" + Cabecera[7]);


            //writer.Close();

        }

        public void AppendLineaRegistro(string[] Registro)
        {


            // {
            //    StreamWriter writer = File.AppendText(path+FileName);
            //    writer.WriteLine("{0}" + "\t" + "{1}" + "\t" + "{2}" + "\t" + "{3}" + "\t" + "{4}" + "\t" + "{5}" + "\t" + "{6}" + "\t" + "{7}" + "\t", Tanque.Temperatura, Tanque.EstadoAspa, Convert.ToByte(Tanque.TermicoAspaESTADO), Convert.ToByte(Tanque.PIDON), Tanque.EstadoEV, DateTime.Now.ToLongTimeString(), BombaVaciadoH1H4.Estado, BombaVaciadoH5H6.Estado);
            //    writer.Close();
            //}
            //catch
            //{
            //    Console.WriteLine("Error");
            //}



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

        //public void AppendTextToFile(TanqueIndustrial Tanque, BombaVaciado BombaVaciadoH1H4, BombaVaciado BombaVaciadoH5H6)
        //{

        //    try
        //    {
        //        StreamWriter writer = File.AppendText(path + FileName);
        //        writer.WriteLine("{0}" + "\t" + "{1}" + "\t" + "{2}" + "\t" + "{3}" + "\t" + "{4}" + "\t" + "{5}" + "\t" + "{6}" + "\t" + "{7}" + "\t", Tanque.Temperatura, Tanque.EstadoAspa, Convert.ToByte(Tanque.TermicoAspaESTADO), Convert.ToByte(Tanque.PIDON), Tanque.EstadoEV, DateTime.Now.ToLongTimeString(), BombaVaciadoH1H4.Estado, BombaVaciadoH5H6.Estado);
        //        writer.Close();
        //    }
        //    catch
        //    {
        //        Console.WriteLine("Error");
        //    }
        //}

        //public void AppendSummary(TanqueIndustrial Tanque)
        //{

        //    try
        //    {
        //        StreamWriter writer = File.AppendText(path + FileName);


        //        writer.WriteLine("------------------------------");
        //        writer.WriteLine("Fecha              ={0}", DateTime.Now.ToLongDateString());   //Fecha captura
        //        writer.WriteLine("Hora               ={0}", DateTime.Now.ToLongTimeString());   //Hora captura 
        //        writer.WriteLine("Tanque             ={0}", Tanque.Nombre);
        //        writer.WriteLine("LOTE               ={0}", Tanque.LOTE);
        //        writer.WriteLine("VARIEDAD           ={0}", Tanque.VARIEDAD);
        //        writer.WriteLine("DESTINO            ={0}", Tanque.DESTINO);
        //        writer.WriteLine("Set Point          ={0}", Tanque.SetPointTemperatura);
        //        writer.WriteLine("Alarma             ={0}", Tanque.TemperaturaAlarma);
        //        writer.WriteLine("-----------------------");
        //        writer.WriteLine("Control Diferido   ={0}", Convert.ToInt16(Tanque.Diferido));
        //        writer.WriteLine("Aspa Diferida      ={0}", Tanque.AspaDiferida);
        //        writer.WriteLine("PID Diferido       ={0}", Tanque.PIDDiferido);

        //        writer.Close();
        //    }
        //    catch
        //    {
        //        Console.WriteLine("Error");
        //    }




        //}

        public void Close()
        {
            w.Close();

        }

        public void KillStreamWriter()
        {
            w.Dispose();

        }

        //public void AppendMuestreoTanque(TanqueIndustrial Tanque)
        //{

        //    //w = File.AppendText(pathainiaoutput);


        //    w.WriteLine("{0}" + "\t" + "{1}" + "\t" + "{2}" + "\t" + "{3}" + "\t" + "{4}" + "\t" + "{5}" + "\t", DateTime.Now.ToLongTimeString(), Tanque.Temperatura, Tanque.AspaOUTPUT, Tanque.TermicoAspaESTADO, Tanque.PIDON, Tanque.EV);
        //    w.Flush();

        //}

        public void AppendCabecera(string[] Cabecera)
        {

            //w = File.AppendText(pathainiaoutput);

            w.WriteLine(Cabecera[0] + "\t" + Cabecera[1] + "\t" + Cabecera[2] + "\t" + Cabecera[3] + "\t" + Cabecera[4] + "\t" + Cabecera[5] + "\t" + Cabecera[6] + "\t" + Cabecera[7] + "\t" + Cabecera[8] + "\t" + Cabecera[9] + "\t" + Cabecera[10] + "\t");
            w.Flush();
        }

        //public void AppendSummaryTanqueIndustrial(TanqueIndustrial Tanque)
        //{

        //    w.WriteLine("------------------------------");
        //    w.WriteLine("Fecha              ={0}", DateTime.Now.ToLongDateString());   //Fecha captura
        //    w.WriteLine("Hora               ={0}", DateTime.Now.ToLongTimeString());   //Hora captura 
        //    w.WriteLine("Tanque             ={0}", Tanque.Nombre);
        //    w.WriteLine("LOTE               ={0}", Tanque.LOTE);
        //    w.WriteLine("VARIEDAD           ={0}", Tanque.VARIEDAD);
        //    w.WriteLine("DESTINO            ={0}", Tanque.DESTINO);
        //    w.WriteLine("Set Point          ={0}", Tanque.SetPointTemperatura);


        //    w.Flush();
        //    //Añadir el resto de variables



        //}

    }
}
