using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Digestor_Suplente_y_Colon
{
    public static class Control
    {
        private static frmDigestoryColonNew frmDigestoryColonNew = null;
        private static frmRecipeConfig frmConfiguration = null;
        private static RecipeTracker recipeTracker = new RecipeTracker();
        public static bool Start_Colon = false;
        public static bool Pause_Colon = false;
        public static bool Resume_Colon = false;
        static bool Simulacion = false;//true;

        public static bool AdultoNiño = true;                          //Modo adulto=true. Modo niño=false;
        public static bool FastMode = false;                                //Modo rápido true. Modo normal false
        static int executionAction = 0;                                     //Al iniciar o acbar ciclo set a 0 (empieza por la uno)
        public static string Acciones = "0";                           //string para almacenar el segundo/minuto de las acciones realizadas
        public static int MuestrasRefresco = 0;                             //Variable contador para visualización de gráficas en refresco
        public static double NumeroPeriodo = 0;                           //Numero de periodos de muestreo
        public static int NumeroCiclo = 0;                             //Número de ciclo del proceso (1 ciclo cada 8 horas)
        static List<Action> listActions = new List<Action>();
        public static string recipeTitle = "No seleccionado";
        static RecipesManager manageXML = new RecipesManager();
        static Connections conexions;

        static CodeTimeChecker CTCTimerT;      //Checker del TimerT de periodo de proceso
        static CodeTimeChecker CTCTimerRefresh;//Checker del Timerrefresh 
        static public DateTime TimeNow;
        static public Stopwatch timePaused = new Stopwatch();
        static public DateTime timeStart;
        static public DateTime timeStartCiclo;
        static public DateTime timeNextAction;
        static public DateTime timeFinCiclo;        
        static public System.Timers.Timer TimerT2 = new System.Timers.Timer(1000);
        static public System.Timers.Timer TimerCheck = new System.Timers.Timer(15000);

        // Cliente TCP para el servidor PH
        static PHServerClient cliente_ph = new PHServerClient();
        static int phServerFailedAttempts = 0;

        //Logger Digestor Suplente
        static Logger LoggerDigestorSuplente;                     //Objeto logger digestor Suplente

        static string[] FieldsDigestorSuplente = new string[14];       //Array string con los 12 campos del digestor suplente a registrar

        static string[] RegistroDigestorSuplenteT = new string[14];    //Array con los 12 registros del periodo de muestreo T

        //Logger Colon
        static Logger LoggerColon;                                //Objeto logger Colon

        static string[] FieldsColon = new string[20];                  //Array string con los 19 campos del colon a registrar

        static string[] RegistroColonT = new string[120];              //Array con los 19 registros del periodo de muestreo T

        //Objetos Digestor Suplente
        static public PortavoDevice PHmetroEstomago;                 //Phmetro USB Estómago
        static public PortavoDevice PHmetroIntestino;                //Phmetro USB Intestino

        static public double PHE;                              //Phmetro USB Estómago
        static public double PHI;                              //Phmetro USB Intestino

        static public PHMeterController MiControlPHEstomago;      //Thread de control PHE
        static public PHMeterController MiControlPHIntestino;     //Thread de control PHI

        static public NIDO BombaCultivo;                       //Bomba de Entrada de medio al digestor suplente
        static public NIDO BombaHClEstomago;                   //Bomba control PH estómago
        static public NIDO BombaPepsina;                       //Bomba adición Pepsina
        static public NIDO BombaTrasvaseE_I;                   //Bomba trasvase Estómago ==> Intestino
        static public NIDO BombaNaOHIntestino;                 //Bomba control PH intestino
        static public NIDO BombaPancreatinaIntestino;          //Bomba adición pancreatina intestino
        // Nuevas bombas del DT2 y DT3
        static public NIDO Bomba_Lipasa;                       //Bomba Lipasa DT2
        static public NIDO Bomba_Extracto_Biliar4;             //Bomba Extracto biliar 4%
        static public NIDO Bomba_Extracto_Biliar2;             //Bomba Extracto biliar 2%

        static public BombaVaciado Bomba_Vaciado_Estomago;     //Bomba control fino vaciado estómago
        static public BombaVaciado Bomba_Vaciado_Intestino;    //Bomba control fino vaciado intestino

        static public NIDO Vaciado_Estomago_Auto_Manual;       //Modo Auto/Manual Bomba fina vaciado estómago
        static public NIDO Vaciado_Estomago_Stop_Start;        //Modo Stop/Start Bomba fina vaciado estómago
        static public NIDO Vaciado_Estomago_Sentido_Giro;      //Sentido giro Bomba fina vaciado estómago
        static public NIDO Vaciado_Intestino_Auto_Manual;      //Modo Auto/Manual Bomba fina vaciado intestino
        static public NIDO Vaciado_Intestino_Stop_Start;       //Modo Stop/Start Bomba fina vaciado intestino
        static public NIDO Vaciado_Intestino_Sentido_Giro;     //Sentido giro Bomba fina vaciado intestino

        //Objetos Colon
        static public PortavoDevice PHmetro0;                        //Phmetro USB Colon Ascendente
        static public PortavoDevice PHmetro1;                        //Phmetro USB Colon transversal
        static public PortavoDevice PHmetro2;                        //Phmetro USB Colon descendente

        public static double PHC0;                             //Phmetro USB Colon Ascendente
        public static double PHC1;                             //Phmetro USB Colon transversal
        public static double PHC2;                             //Phmetro USB Colon descendente

        public static PHMeterController MiControlPH0;             //Thread de control PH del tanque0 Colon Ascendente
        public static PHMeterController MiControlPH1;             //Thread de control PH del tanque1 Colon transversal
        public static PHMeterController MiControlPH2;             //Thread de control PH del tanque2 Colon descendente

        public static NIDI SensorNivel0;                       //Sensor nivel 0 Colon Ascendente
        public static NIDI SensorNivel1;                       //Sensor nivel 1 Colon tranversal
        public static NIDI SensorNivel2;                       //Sensor nivel 2 Colon descendente

        public static LevelController MiControlNivel0;            //Thread de control Nivel del tanque0 Colon Ascendente
        public static LevelController MiControlNivel1;            //Thread de control Nivel del tanque1 Colon transversal
        public static LevelController MiControlNivel2;            //Thread de control Nivel del tanque2 Colon descendente

        public static NIDO BombaEntrada;                       //Bomba de entrada al colon BombaVaciado intestino tension
        public static NIDO Bomba0_1;                           //Bomba trasvase 0==>1
        public static NIDO Bomba1_2;                           //Bomba trasvase 1==>2
        public static NIDO BombaSalida;                        //Bomba salida colon
        public static NIDO BombaPH0;                           //Bomba control PH0 Colon ascendente
        public static NIDO BombaPH1;                           //Bomba control PH1 Colon transversal
        public static NIDO BombaPH2;                           //Bomba control PH2 Colon descendente

        // Instanciamos las bombas y phmetros segun el archivo de deficion del equipo (pines Bombas, caracteristicas Bombas, id pHmetro...)        
        public static async Task<bool> defineIO()
        {
            Console.WriteLine("1 Instanciamos Actuadores NI");

            for (int i = 0; i < conexions.conexionsNI.Count; i++)
            {
                NIConnection conexionNI = conexions.conexionsNI[i];
                switch (conexionNI.name)
                {
                    case Config.Devices.BombaCultivo:
                        BombaCultivo = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaHClEstomago:
                        BombaHClEstomago = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaPepsina:
                        BombaPepsina = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
#if FULL_INST
                    case Config.Devices.BombaLipasa:
                        Bomba_Lipasa = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaExtractoBiliar4:
                        Bomba_Extracto_Biliar4 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaExtractoBiliar2:
                        Bomba_Extracto_Biliar2 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
#endif
                    case Config.Devices.BombaTrasvaseE_I:
                        BombaTrasvaseE_I = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                   
                    case Config.Devices.BombaPancreatinaIntestino:
                        BombaPancreatinaIntestino = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaNaOHIntestino:
                        BombaNaOHIntestino = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaEntrada:
                        BombaEntrada = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.Bomba0_1:
                        Bomba0_1 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.Bomba1_2:
                        Bomba1_2 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaSalida:
                        BombaSalida = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaPH0:
                        BombaPH0 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaPH1:
                        BombaPH1 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaPH2:
                        BombaPH2 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.DevicesActions.Vaciado_Estomago_Auto_Manual:
                        Vaciado_Estomago_Auto_Manual = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.DevicesActions.Vaciado_Estomago_Stop_Start:
                        Vaciado_Estomago_Stop_Start = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.DevicesActions.Vaciado_Estomago_Sentido_Giro:
                        Vaciado_Estomago_Sentido_Giro = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaVaciadoEstomago:
                        Bomba_Vaciado_Estomago = new BombaVaciado("Estomago", conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.line, Vaciado_Estomago_Auto_Manual, Vaciado_Estomago_Stop_Start, Vaciado_Estomago_Sentido_Giro);
                        break;
                    case Config.DevicesActions.Vaciado_Intestino_Auto_Manual:
                        Vaciado_Intestino_Auto_Manual = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.DevicesActions.Vaciado_Intestino_Stop_Start:
                        Vaciado_Intestino_Stop_Start = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.DevicesActions.Vaciado_Intestino_Sentido_Giro:
                        Vaciado_Intestino_Sentido_Giro = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.BombaVaciadoIntestino:
                        Bomba_Vaciado_Intestino = new BombaVaciado("Intestino", conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.line, Vaciado_Intestino_Auto_Manual, Vaciado_Intestino_Stop_Start, Vaciado_Intestino_Sentido_Giro);
                        break;

                    case Config.Devices.MiControlNivel0:
                        SensorNivel0 = new NIDI(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.MiControlNivel1:
                        SensorNivel1 = new NIDI(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case Config.Devices.MiControlNivel2:
                        SensorNivel2 = new NIDI(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                }
            }

            for (int i = 0; i < conexions.bombasVaciado.Count; i++)
            {
                BombaVaciadoCalibracion bombaVaciadoCalibracion = conexions.bombasVaciado[i];
                switch (bombaVaciadoCalibracion.name)
                {
                    case Config.Devices.BombaVaciadoEstomago:
                        Bomba_Vaciado_Estomago.Mrpm = bombaVaciadoCalibracion.mrpm;
                        Bomba_Vaciado_Estomago.Nrpm = bombaVaciadoCalibracion.nrpm;
                        Bomba_Vaciado_Estomago.Mcaudal = bombaVaciadoCalibracion.mcaudal;
                        Bomba_Vaciado_Estomago.Ncaudal = bombaVaciadoCalibracion.ncaudal;
                        break;
                    case Config.Devices.BombaVaciadoIntestino:
                        Bomba_Vaciado_Intestino.Mrpm = bombaVaciadoCalibracion.mrpm;
                        Bomba_Vaciado_Intestino.Nrpm = bombaVaciadoCalibracion.nrpm;
                        Bomba_Vaciado_Intestino.Mcaudal = bombaVaciadoCalibracion.mcaudal;
                        Bomba_Vaciado_Intestino.Ncaudal = bombaVaciadoCalibracion.ncaudal;
                        break;
                }
            }

            MiControlNivel0 = new LevelController(Bomba0_1, SensorNivel0, 1000);
            MiControlNivel1 = new LevelController(Bomba1_2, SensorNivel1, 1000);
            MiControlNivel2 = new LevelController(BombaSalida, SensorNivel2, 1000);

            Console.WriteLine("3 Instanciamos Phmetros TCP");
            await InitializePHMeters();

            FieldsDigestorSuplente[0] = "Id";
            FieldsDigestorSuplente[1] = BombaCultivo.Name;
            FieldsDigestorSuplente[2] = BombaHClEstomago.Name;
            FieldsDigestorSuplente[3] = BombaTrasvaseE_I.Name;
            FieldsDigestorSuplente[4] = BombaPancreatinaIntestino.Name;
            FieldsDigestorSuplente[5] = BombaNaOHIntestino.Name;
            FieldsDigestorSuplente[6] = "PHmetroEstomago";//PHmetroEstomago.Name;
            FieldsDigestorSuplente[7] = "PHmetroIntestino";//PHmetroIntestino.Name;
            FieldsDigestorSuplente[8] = "PHEref";
            FieldsDigestorSuplente[9] = "PHIref";
            FieldsDigestorSuplente[10] = "Ciclo";
            FieldsDigestorSuplente[11] = "Hora";
            FieldsDigestorSuplente[12] = BombaPepsina.Name;
            FieldsDigestorSuplente[13] = "Fecha";


            FieldsColon[0] = "Id";
            FieldsColon[1] = BombaEntrada.Name;
            FieldsColon[2] = Bomba0_1.Name;
            FieldsColon[3] = Bomba1_2.Name;
            FieldsColon[4] = BombaSalida.Name;
            FieldsColon[5] = BombaPH0.Name;
            FieldsColon[6] = BombaPH1.Name;
            FieldsColon[7] = BombaPH2.Name;
            FieldsColon[8] = SensorNivel0.Name;
            FieldsColon[9] = SensorNivel1.Name;
            FieldsColon[10] = SensorNivel2.Name;
            FieldsColon[11] = "Phmetro0";//PHmetro0.Name;
            FieldsColon[12] = "Phmetro1";//PHmetro1.Name;
            FieldsColon[13] = "Phmetro2";//PHmetro2.Name;
            FieldsColon[14] = "PH0ref";
            FieldsColon[15] = "PH1ref";
            FieldsColon[16] = "PH2ref";
            FieldsColon[17] = "Ciclo";
            FieldsColon[18] = "Hora";
            FieldsColon[19] = "Fecha";

            return true;
        }

        public static async Task InitControlAsync(frmDigestoryColonNew main)
        {
            frmDigestoryColonNew = main;

            CTCTimerT = new CodeTimeChecker("TimerT");
            CTCTimerRefresh = new CodeTimeChecker("TimerRefresh");

            conexions = ConnectionsXML.GetApplicationConnections(Config.configIOFile);
            await defineIO();

            TimerT2.Elapsed += new ElapsedEventHandler(OnTimedEvent);// Hook up the Elapsed event for the timer.
            TimerT2.Interval = 1000; // Check the action each 700 ms (dont lose any second)
            TimerT2.Start();
            TimerCheck.Elapsed += new ElapsedEventHandler(CheckPHStatus);
        }

        public static async void InitControl(frmDigestoryColonNew main)
        {
            try
            {
                await InitControlAsync(main);
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Error inicializando control: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void controlBombaONOFF(NIDO bombaONOFF, Instruction instruction)
        {
            // Accion de la bombaEstomago y traduccion del resto de instrucciones ON/OFF Caudal Sentido...
            if (instruction.action == Config.Actions.Timer)
                bombaONOFF.SetTimer(Double.Parse(instruction.value, System.Globalization.CultureInfo.InvariantCulture), FastMode); //Temporización bomba alimentación
            else if (instruction.action == Config.Actions.Start)
            {
                bombaONOFF.SetDO(true);
            }
            else if (instruction.action == Config.Actions.Stop)
            {
                bombaONOFF.SetDO(false);
            }
        }

        public static void controlBombaCaudal(BombaVaciado bombaCaudal, NIDO bombaTension, Instruction instruction)
        {
            // Accion de la bombaEstomago y traduccion del resto de instrucciones ON/OFF Caudal Sentido...
            if (instruction.action == Config.Actions.SetCaudal)
                bombaCaudal.SetCaudal(Double.Parse(instruction.value, System.Globalization.CultureInfo.InvariantCulture));        //Set del caudal inicial
            else if (instruction.action == Config.Actions.Start)
            {
                bombaCaudal.Start();
                bombaTension.SetDO(true);
            }
            else if (instruction.action == Config.Actions.Stop)
            {
                bombaCaudal.Stop();
                bombaTension.SetDO(false);
            }
            else if (instruction.action == Config.Actions.Timer)
            {
                bombaCaudal.SetTimer(Double.Parse(instruction.value, System.Globalization.CultureInfo.InvariantCulture), FastMode); //Temporización bomba alimentación
                bombaTension.SetDO(true);
            }
        }

        public static async Task<bool> InitializePHMeters()
        {
            PHmetroEstomago = new PortavoDevice(Properties.Settings.Default.ControlPHE.ToString());
            await PHmetroEstomago.Conectar();

            PHmetroIntestino = new PortavoDevice(Properties.Settings.Default.ControlPHI.ToString());
            await PHmetroIntestino.Conectar();

            PHmetro0 = new PortavoDevice(Properties.Settings.Default.ControlPH0.ToString());
            await PHmetro0.Conectar();

            PHmetro1 = new PortavoDevice(Properties.Settings.Default.ControlPH1.ToString());
            await PHmetro1.Conectar();

            PHmetro2 = new PortavoDevice(Properties.Settings.Default.ControlPH2.ToString());
            await PHmetro2.Conectar();


            MiControlPH0 = new PHMeterController(BombaPH0, PHmetro0, 1000, PHC0, Properties.Settings.Default.PH0Type);
            MiControlPH1 = new PHMeterController(BombaPH1, PHmetro1, 1000, PHC1, Properties.Settings.Default.PH1Type);
            MiControlPH2 = new PHMeterController(BombaPH2, PHmetro2, 1000, PHC2, Properties.Settings.Default.PH2Type);
            MiControlPHEstomago = new PHMeterController(BombaHClEstomago, PHmetroEstomago, 1000, PHE, Properties.Settings.Default.PHEType);
            MiControlPHIntestino = new PHMeterController(BombaNaOHIntestino, PHmetroIntestino, 1000, PHI, Properties.Settings.Default.PHIType);

            return true;
        }

        // Método para leer datos del servidor PH y actualizar los dispositivos
        private static void PH_reader_Tick()
        {
            if (!cliente_ph.is_connected) // Solo intenta reconectar si no está conectado
            {
                if (phServerFailedAttempts < 5)
                {
                    cliente_ph.connect();
                    if (!cliente_ph.is_connected)
                    {
                        phServerFailedAttempts++;
                    }
                }
                // Si ya ha fallado 5 veces, no intenta más
            }
            if (cliente_ph.is_connected) // Si estaba conectado o ha conseguido conectar
            {
                try
                {
                    phServerFailedAttempts = 0; // Reset si está conectado
                    Dictionary<string, (float temp, float ph)> ph_data = cliente_ph.read_all();
                    update_portavo_devices_values(ph_data);
                }
                catch
                {
                    cliente_ph.close();
                }
                
            }
        }

        private static void update_portavo_devices_values(Dictionary<string, (float temp, float ph)> ph_data)
        {
            // Estómago
            var serial = PHmetroEstomago.SerialNumber;
            if (!string.IsNullOrEmpty(serial) && ph_data.TryGetValue(serial, out var values))
            {
                PHmetroEstomago.Temperature = (values.temp > 10 && values.temp < 80) ? values.temp : -1;
                PHmetroEstomago.TemperaturaPhmetro = PHmetroEstomago.Temperature;
                PHmetroEstomago.PH = (values.ph >= 0 && values.ph <= 14) ? values.ph : -1;
            }

            // Intestino
            serial = PHmetroIntestino.SerialNumber;
            if (!string.IsNullOrEmpty(serial) && ph_data.TryGetValue(serial, out values))
            {
                PHmetroIntestino.Temperature = (values.temp > 10 && values.temp < 80) ? values.temp : -1;
                PHmetroIntestino.TemperaturaPhmetro = PHmetroIntestino.Temperature;
                PHmetroIntestino.PH = (values.ph >= 0 && values.ph <= 14) ? values.ph : -1;
            }

            // Colon Ascendente
            serial = PHmetro0.SerialNumber;
            if (!string.IsNullOrEmpty(serial) && ph_data.TryGetValue(serial, out values))
            {
                PHmetro0.Temperature = (values.temp > 10 && values.temp < 80) ? values.temp : -1;
                PHmetro0.TemperaturaPhmetro = PHmetro0.Temperature;
                PHmetro0.PH = (values.ph >= 0 && values.ph <= 14) ? values.ph : -1;
            }

            // Colon Transversal
            serial = PHmetro1.SerialNumber;
            if (!string.IsNullOrEmpty(serial) && ph_data.TryGetValue(serial, out values))
            {
                PHmetro1.Temperature = (values.temp > 10 && values.temp < 80) ? values.temp : -1;
                PHmetro1.TemperaturaPhmetro = PHmetro1.Temperature;
                PHmetro1.PH = (values.ph >= 0 && values.ph <= 14) ? values.ph : -1;
            }

            // Colon Descendente
            serial = PHmetro2.SerialNumber;
            if (!string.IsNullOrEmpty(serial) && ph_data.TryGetValue(serial, out values))
            {
                PHmetro2.Temperature = (values.temp > 10 && values.temp < 80) ? values.temp : -1;
                PHmetro2.TemperaturaPhmetro = PHmetro2.Temperature;
                PHmetro2.PH = (values.ph >= 0 && values.ph <= 14) ? values.ph : -1;
            }
        }

        // Métodos Restart simplificados - no necesitan reconexión individual
        public static async void RestartStomachPHMeter()
        {
            PHmetroEstomago.SN = Properties.Settings.Default.ControlPHE.ToString();
            await PHmetroEstomago.Conectar();
            MiControlPHEstomago = new PHMeterController(BombaHClEstomago, PHmetroEstomago, 1000, PHE, Properties.Settings.Default.PHEType);
        }

        public static async void RestartIntestinePHMeter()
        {
            PHmetroIntestino.SN = Properties.Settings.Default.ControlPHI.ToString();
            await PHmetroIntestino.Conectar();
            MiControlPHIntestino = new PHMeterController(BombaNaOHIntestino, PHmetroIntestino, 1000, PHI, Properties.Settings.Default.PHIType);
        }

        public static async void RestartPH0PHMeter()
        {
            PHmetro0.SN = Properties.Settings.Default.ControlPH0.ToString();
            await PHmetro0.Conectar();
            MiControlPH0 = new PHMeterController(BombaPH0, PHmetro0, 1000, PHC0, Properties.Settings.Default.PH0Type);
        }
        public static async void RestartPH1PHMeter()
        {
            PHmetro1.SN = Properties.Settings.Default.ControlPH1.ToString();
            await PHmetro1.Conectar();
            MiControlPH1 = new PHMeterController(BombaPH1, PHmetro1, 1000, PHC1, Properties.Settings.Default.PH1Type);
        }
        public static async void RestartPH2PHMeter()
        {
            PHmetro2.SN = Properties.Settings.Default.ControlPH2.ToString();
            await PHmetro2.Conectar();
            MiControlPH2 = new PHMeterController(BombaPH2, PHmetro2, 1000, PHC2, Properties.Settings.Default.PH2Type);
        }

        public static void controlPH(PHMeterController controlPH, Instruction instruction, out double PHRef)
        {
            PHRef = controlPH.PHref;
            // Accion del pHmetro
            if (instruction.action == Config.Actions.Start)
                controlPH.Start();
            else if (instruction.action == Config.Actions.Stop)
                controlPH.Stop();
            else if (instruction.action == Config.Actions.Set)
            {
                controlPH.SetPH(Double.Parse(instruction.value, System.Globalization.CultureInfo.InvariantCulture));
                PHRef = Double.Parse(instruction.value, System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        // Funcion que convierte cada instruccion STRING[] en accion real
        public static void convertAction(Action actionNow)
        {
            for (int i = 0; i < actionNow.instructions.Count; i++)
            {
                Instruction instruction = actionNow.instructions[i];
                switch (instruction.name)
                {
                    case Config.Devices.BombaCultivo:
                        controlBombaONOFF(BombaCultivo, instruction);
                        break;
                    case Config.Devices.BombaHClEstomago:
                        controlBombaONOFF(BombaHClEstomago, instruction);
                        break;
                    case Config.Devices.BombaTrasvaseE_I:
                        controlBombaONOFF(BombaTrasvaseE_I, instruction);
                        break;
                    case Config.Devices.BombaNaOHIntestino:
                        controlBombaONOFF(BombaNaOHIntestino, instruction);
                        break;
                    case Config.Devices.BombaPancreatinaIntestino:
                        controlBombaONOFF(BombaPancreatinaIntestino, instruction);
                        break;
                    case Config.Devices.BombaPepsina:
                        controlBombaONOFF(BombaPepsina, instruction);
                        break;
                    case Config.Devices.BombaEntrada:
                        controlBombaONOFF(BombaEntrada, instruction);
                        break;
                    case Config.Devices.Bomba0_1:
                        controlBombaONOFF(Bomba0_1, instruction);
                        break;
                    case Config.Devices.Bomba1_2:
                        controlBombaONOFF(Bomba1_2, instruction);
                        break;
                    case Config.Devices.BombaSalida:
                        controlBombaONOFF(BombaSalida, instruction);
                        break;
                    case Config.Devices.BombaPH0:
                        controlBombaONOFF(BombaPH0, instruction);
                        break;
                    case Config.Devices.BombaPH1:
                        controlBombaONOFF(BombaPH1, instruction);
                        break;
                    case Config.Devices.BombaPH2:
                        controlBombaONOFF(BombaPH2, instruction);
                        break;
#if FULL_INST
                    case Config.Devices.BombaLipasa:
                        controlBombaONOFF(Bomba_Lipasa, instruction);
                        break;
                    case Config.Devices.BombaExtractoBiliar4:
                        controlBombaONOFF(Bomba_Extracto_Biliar4, instruction);
                        break;
                    case Config.Devices.BombaExtractoBiliar2:
                        controlBombaONOFF(Bomba_Extracto_Biliar2, instruction);
                        break;
#endif
                    case Config.Devices.BombaVaciadoEstomago:
                        controlBombaCaudal(Bomba_Vaciado_Estomago, BombaTrasvaseE_I, instruction);
                        break;
                    case Config.Devices.BombaVaciadoIntestino:
                        controlBombaCaudal(Bomba_Vaciado_Intestino, BombaEntrada, instruction);
                        break;

                    case Config.Devices.MiControlPHEstomago:
                        controlPH(MiControlPHEstomago, instruction, out PHE);
                        break;
                    case Config.Devices.MiControlPHIntestino:
                        controlPH(MiControlPHIntestino, instruction, out PHI);
                        break;
                    case Config.Devices.MiControlPH0:
                        controlPH(MiControlPH0, instruction, out PHC0);
                        break;
                    case Config.Devices.MiControlPH1:
                        controlPH(MiControlPH1, instruction, out PHC1);
                        break;
                    case Config.Devices.MiControlPH2:
                        controlPH(MiControlPH2, instruction, out PHC2);
                        break;

                    case Config.Devices.MiControlNivel0:
                        // Accion del pHmetro estomago
                        if (instruction.action == Config.Actions.Start)
                            MiControlNivel0.Start();
                        else if (instruction.action == Config.Actions.Stop)
                            MiControlNivel0.Stop();
                        break;

                    case Config.Devices.MiControlNivel1:
                        // Accion del pHmetro estomago
                        if (instruction.action == Config.Actions.Start)
                            MiControlNivel1.Start();
                        else if (instruction.action == Config.Actions.Stop)
                            MiControlNivel1.Stop();
                        break;

                    case Config.Devices.MiControlNivel2:
                        // Accion del pHmetro estomago
                        if (instruction.action == Config.Actions.Start)
                            MiControlNivel2.Start();
                        else if (instruction.action == Config.Actions.Stop)
                            MiControlNivel2.Stop();
                        break;

                    case Config.Actions.Restart:
                        Restart();
                        break;
                    case Config.Actions.StopStomach:
                        StopEstomago();
                        break;
                    case Config.Actions.StopIntestine:
                        StopIntestino();
                        break;
                    case Config.Actions.StopColon:
                        StopColon();
                        break;
                    case Config.Actions.StopSystem:
                        StopSystem();
                        break;

                    default:
                        Console.WriteLine("Default case");
                        break;
                }
            }
        }

        public static void checkTimeChange()
        {
            if (executionAction >= listActions.Count)
            {
                // Verificar si la última acción contiene un Restart
                if (listActions.Count > 0 && HasRestartInstruction(listActions[listActions.Count - 1]))
                {
                    // Si la última acción es Restart, reiniciar automáticamente
                    Console.WriteLine("Última acción contiene Restart - Reiniciando automáticamente el ciclo " + (NumeroCiclo + 1));
                    Restart();
                }
                else
                {
                    // Comportamiento normal: finalizar el programa
                    Start_Colon = false;
                    MessageBox.Show("Fin del programa", "Alerta");
                }
            }
            else
            {
                // Obtenemos el tiempo en el que hay que aplicar la siguiente accion (Modo normal(false) o rapido(true) = en min o en seg)
                if (FastMode)
                    timeNextAction = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[executionAction].time + (int)timePaused.Elapsed.TotalSeconds)));
                else
                    timeNextAction = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[executionAction].time * 60 + (int)timePaused.Elapsed.TotalSeconds)));

                if (TimeNow >= timeNextAction)
                {
                    double time = listActions[executionAction].time;
                    if (!FastMode)
                        time *= 60;
                    recipeTracker.Update(time, executionAction, NumeroCiclo);
                    executionAction++;
                    Acciones = executionAction.ToString();
                    // Ejecutamos las instrucciones de esta accion
                    convertAction(listActions[executionAction-1]);
                }
                else
                {
                    recipeTracker.Update(NumeroPeriodo, executionAction, NumeroCiclo);
                }
            }

        }

        // Método auxiliar para verificar si una acción contiene una instrucción de Restart
        private static bool HasRestartInstruction(Action action)
        {
            if (action?.instructions != null)
            {
                foreach (var instruction in action.instructions)
                {
                    if (instruction.action == Config.Actions.Restart)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static void CheckPHStatus(object source, ElapsedEventArgs e)
        {
            try
            {
                if (PHmetroEstomago != null)
                    _CheckPHStatus(PHmetroEstomago);
                if (PHmetroIntestino != null)
                    _CheckPHStatus(PHmetroIntestino);
                if (PHmetro0 != null)
                    _CheckPHStatus(PHmetro0);
                if (PHmetro1 != null)
                    _CheckPHStatus(PHmetro1);
                if (PHmetro2 != null)
                    _CheckPHStatus(PHmetro2);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en CheckPHStatus: " + ex.ToString());
            }
        }

        // Simplificado: ya no necesitamos reiniciar todo el sistema
        private static async void _CheckPHStatus(PortavoDevice pDevice)
        {
            try
            {
                if (pDevice == null)
                    return;

                if (pDevice.ResetAllPortavo)
                {
                    TimerT2.Stop();
                    try
                    {
                        System.Threading.Thread.Sleep(2000);
                        pDevice.LogToDevice("Critical error found: restarting PH meters...");
                        Console.WriteLine("Reiniciando phmetros");
                        await InitializePHMeters();
                        pDevice.LogToDevice("phmetros reset");
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine("Error reiniciando phmetros: " + ex.Message);
                        Console.WriteLine("Error reiniciando phmetros: " + ex.ToString());
                    }
                    TimerT2.Start();
                }
                else if (pDevice.FailingPortavo)
                {
                    TimerT2.Stop();
                    try
                    {
                        System.Threading.Thread.Sleep(2000);
                        pDevice.LogToDevice("Error: device failing for more than 15 times, reconnecting...");
                        Console.WriteLine("Reconectando device");
                        await pDevice.Conectar();
                        pDevice.LogToDevice("reconectado");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error reconectando device: " + ex.Message);
                        Console.WriteLine("Error reconectando device: " + ex.ToString());
                    }
                    TimerT2.Start();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en _CheckPHStatus: " + ex.ToString());
            }
        }

        public static async void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            try
            {
                TimeNow = DateTime.UtcNow;           //Leemos la hora en este momento

                if (Start_Colon == true)
                {
                    CTCTimerT.Start();
                    NumeroPeriodo = (int)(TimeNow - timeStartCiclo).TotalSeconds - (int)timePaused.Elapsed.TotalSeconds;

                    checkTimeChange();

#region REGISTRO DEL DIGESTOR

                    try
                    {
                        if (BombaCultivo != null && BombaHClEstomago != null && BombaTrasvaseE_I != null && 
                            BombaPancreatinaIntestino != null && BombaNaOHIntestino != null && PHmetroEstomago != null && 
                            PHmetroIntestino != null && BombaPepsina != null)
                        {
                            RegistroDigestorSuplenteT[0] = NumeroPeriodo.ToString();
                            RegistroDigestorSuplenteT[1] = Convert.ToInt16(BombaCultivo.GetDO()).ToString();
                            RegistroDigestorSuplenteT[2] = Convert.ToInt16(BombaHClEstomago.GetDO()).ToString();
                            RegistroDigestorSuplenteT[3] = Convert.ToInt16(BombaTrasvaseE_I.GetDO()).ToString();
                            RegistroDigestorSuplenteT[4] = Convert.ToInt16(BombaPancreatinaIntestino.GetDO()).ToString();
                            RegistroDigestorSuplenteT[5] = Convert.ToInt16(BombaNaOHIntestino.GetDO()).ToString();
                            RegistroDigestorSuplenteT[6] = PHmetroEstomago.PH.ToString();
                            RegistroDigestorSuplenteT[7] = PHmetroIntestino.PH.ToString();
                            RegistroDigestorSuplenteT[8] = PHE.ToString();//Esto hay que cambiarlo
                            RegistroDigestorSuplenteT[9] = PHI.ToString();
                            RegistroDigestorSuplenteT[10] = NumeroCiclo.ToString();
                            RegistroDigestorSuplenteT[11] = TimeNow.ToString();
                            RegistroDigestorSuplenteT[12] = Convert.ToInt16(BombaPepsina.GetDO()).ToString();
                            RegistroDigestorSuplenteT[13] = DateTime.Now.Date.ToShortDateString();

                            if (LoggerDigestorSuplente != null)
                            {
                                LoggerDigestorSuplente.AppendLineaRegistro(RegistroDigestorSuplenteT);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error en registro digestor suplente: " + ex.ToString());
                    }

#endregion

#region REGISTRO DEL COLON

                    try
                    {
                        if (BombaEntrada != null && Bomba0_1 != null && Bomba1_2 != null && BombaSalida != null &&
                            BombaPH0 != null && BombaPH1 != null && BombaPH2 != null && SensorNivel0 != null &&
                            SensorNivel1 != null && SensorNivel2 != null && PHmetro0 != null && PHmetro1 != null && PHmetro2 != null)
                        {
                            RegistroColonT[0] = NumeroPeriodo.ToString();
                            RegistroColonT[1] = Convert.ToInt16(BombaEntrada.GetDO()).ToString();
                            RegistroColonT[2] = Convert.ToInt16(Bomba0_1.GetDO()).ToString();
                            RegistroColonT[3] = Convert.ToInt16(Bomba1_2.GetDO()).ToString();
                            RegistroColonT[4] = Convert.ToInt16(BombaSalida.GetDO()).ToString();
                            RegistroColonT[5] = Convert.ToInt16(BombaPH0.GetDO()).ToString();
                            RegistroColonT[6] = Convert.ToInt16(BombaPH1.GetDO()).ToString();
                            RegistroColonT[7] = Convert.ToInt16(BombaPH2.GetDO()).ToString();
                            RegistroColonT[8] = Convert.ToInt16(SensorNivel0.GetDI()).ToString();
                            RegistroColonT[9] = Convert.ToInt16(SensorNivel1.GetDI()).ToString();
                            RegistroColonT[10] = Convert.ToInt16(SensorNivel2.GetDI()).ToString();
                            RegistroColonT[11] = PHmetro0.PH.ToString();
                            RegistroColonT[12] = PHmetro1.PH.ToString();
                            RegistroColonT[13] = PHmetro2.PH.ToString();
                            RegistroColonT[14] = PHC0.ToString();
                            RegistroColonT[15] = PHC1.ToString();
                            RegistroColonT[16] = PHC2.ToString();
                            RegistroColonT[17] = NumeroCiclo.ToString();
                            RegistroColonT[18] = TimeNow.ToString();
                            RegistroColonT[19] = DateTime.Now.Date.ToShortDateString();

                            if (LoggerColon != null)
                            {
                                LoggerColon.AppendLineaRegistro(RegistroColonT);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error en registro colon: " + ex.ToString());
                    }

#endregion

                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine("/////////////////////TIMER PROCESO/////////////////////////");
                    Console.WriteLine("/////////////////////Hora Actual= {0}/////////////////////////", TimeNow);

                    CTCTimerT.Stop();
                    CTCTimerT.GetElapsedMilliseconds();
                    CTCTimerT.Reset();
                }

                MuestrasRefresco = MuestrasRefresco + 1;
                Console.WriteLine("TIMER REFRESCO");

#region LECTURA DE PHMETROS Y SENSORES DE NIVEL

                try
                {
                    // Leer datos del servidor PH
                    PH_reader_Tick();

                    // Actualizar los valores de PH en los dispositivos con verificación null
                    if (PHmetroEstomago != null)
                        await PHmetroEstomago.ReadSensorPH();
                    if (PHmetroIntestino != null)
                        await PHmetroIntestino.ReadSensorPH();
                    if (PHmetro0 != null)
                        await PHmetro0.ReadSensorPH();
                    if (PHmetro1 != null)
                        await PHmetro1.ReadSensorPH();
                    if (PHmetro2 != null)
                        await PHmetro2.ReadSensorPH();

                    if (SensorNivel0 != null)
                        SensorNivel0.ReadDI();
                    if (SensorNivel1 != null)
                        SensorNivel1.ReadDI();
                    if (SensorNivel2 != null)
                        SensorNivel2.ReadDI();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error leyendo sensores PH y nivel: " + ex.ToString());
                }

#endregion

                try
                {
                    RefreshGuiGeneral();
                    RefreshGuiColon();
                    RefreshGuiDigestorSuplente();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error actualizando GUI: " + ex.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error crítico en OnTimedEvent: " + ex.ToString());
            }
        }

        public static void ClearGraphs()
        {
            try
            {
                if (frmDigestoryColonNew != null && !frmDigestoryColonNew.IsDisposed)
                {
                    if (frmDigestoryColonNew.InvokeRequired)
                    {
                        frmDigestoryColonNew.BeginInvoke(new MethodInvoker(() =>
                        {
                            try
                            {
                                frmDigestoryColonNew.ClearGraphs();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error en ClearGraphs (BeginInvoke): " + ex.ToString());
                            }
                        }));
                    }
                    else
                    {
                        frmDigestoryColonNew.ClearGraphs();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en ClearGraphs: " + ex.ToString());
            }
        }

        public static void RefreshGuiGeneral()
        {
            try
            {
                if (frmDigestoryColonNew != null && !frmDigestoryColonNew.IsDisposed)
                {
                    if (frmDigestoryColonNew.InvokeRequired)
                    {
                        frmDigestoryColonNew.BeginInvoke(new MethodInvoker(() =>
                        {
                            try
                            {
                                frmDigestoryColonNew.RefreshGuiGeneral();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error en RefreshGuiGeneral (BeginInvoke): " + ex.ToString());
                            }
                        }));
                    }
                    else
                    {
                        frmDigestoryColonNew.RefreshGuiGeneral();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en RefreshGuiGeneral: " + ex.ToString());
            }
        }

        public static void RefreshGuiDigestorSuplente()     //Refresca indicadores Digestor Suplente
        {
            try
            {
                if (frmDigestoryColonNew != null && !frmDigestoryColonNew.IsDisposed)
                {
                    if (frmDigestoryColonNew.InvokeRequired)
                    {
                        frmDigestoryColonNew.BeginInvoke(new MethodInvoker(() =>
                        {
                            try
                            {
                                frmDigestoryColonNew.RefreshDigestorSuplenteGui();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error en RefreshDigestorSuplenteGui (BeginInvoke): " + ex.ToString());
                            }
                        }));
                    }
                    else
                    {
                        frmDigestoryColonNew.RefreshDigestorSuplenteGui();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en RefreshGuiDigestorSuplente: " + ex.ToString());
            }
        }

        public static void RefreshGuiColon()                 //Refresca indicadores del Colon
        {
            try
            {
                if (frmDigestoryColonNew != null && !frmDigestoryColonNew.IsDisposed)
                {
                    if (frmDigestoryColonNew.InvokeRequired)
                    {
                        frmDigestoryColonNew.BeginInvoke(new MethodInvoker(() =>
                        {
                            try
                            {
                                frmDigestoryColonNew.RefreshColonGui();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error en RefreshColonGui (BeginInvoke): " + ex.ToString());
                            }
                        }));
                    }
                    else
                    {
                        frmDigestoryColonNew.RefreshColonGui();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en RefreshGuiColon: " + ex.ToString());
            }
        }

        public static void Restart()                           //Restart de ciclo
        {
            Console.WriteLine("RESTART: NUEVO CICLO");

            ClearGraphs();

            NumeroCiclo++;
            executionAction = 0;
            timePaused.Reset();

            timeStartCiclo = TimeNow;
            if (FastMode)
                timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, (int)listActions[listActions.Count - 1].time));
            else
                timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[listActions.Count - 1].time * 60)));
        }

        public static void StopEstomago()                     //Para los objetos del estómago
        {
            try
            {
                MiControlPHEstomago.Stop();                 //Stop thread de control PHE

                if((bool)(BombaCultivo?.Status))                     // Condicion porque se usa la misma bomba
                    BombaCultivo.SetDO(false);                  //Stop Bomba entrada cultivo 
                BombaPepsina?.SetDO(false);                  //Stop Bomba Pepsina
                BombaHClEstomago?.SetDO(false);              //Stop Bomba HCl Estómago
                if ((bool)(Bomba_Lipasa?.Status))                     // Condicion porque se usa la misma bomba
                    Bomba_Lipasa.SetDO(false);

                BombaCultivo?.StopTimer();
                BombaPepsina?.StopTimer();
            }

            catch
            {
                BombaCultivo?.SetDO(false);                  //Stop Bomba entrada cultivo 
                BombaPepsina?.SetDO(false);                  //Stop Bomba Pepsina
                BombaHClEstomago?.SetDO(false);              //Stop Bomba HCl Estómago
            }
        }

        public static void StopIntestino()                    //Para los objetos del intestino
        {
            try
            {
                MiControlPHIntestino?.Stop();                //Stop thread de control PHI

                BombaTrasvaseE_I?.SetDO(false);              //Stop Bomba trasvase Estómago==> Intestino
                BombaPancreatinaIntestino?.SetDO(false);     //Stop Bomba adición pancreatina intestino
                BombaNaOHIntestino?.SetDO(false);            //Stop Bomba control PH intestino
                Bomba_Extracto_Biliar2?.SetDO(false);
                Bomba_Extracto_Biliar4?.SetDO(false);

                BombaTrasvaseE_I?.StopTimer();
                BombaPancreatinaIntestino?.StopTimer();

            }
            catch
            {
                BombaTrasvaseE_I?.SetDO(false);              //Stop Bomba trasvase Estómago==> Intestino
                BombaPancreatinaIntestino?.SetDO(false);     //Stop Bomba adición pancreatina intestino
                BombaNaOHIntestino?.SetDO(false);            //Stop Bomba control PH intestino
            }
        }

        public static void StopColon()                        //Para los objetos del colon
        {
            try
            {
                MiControlPH0?.Stop();
                MiControlPH1?.Stop();
                MiControlPH2?.Stop();

                MiControlNivel0?.Stop();
                MiControlNivel1?.Stop();
                MiControlNivel2?.Stop();

                BombaEntrada?.SetDO(false);
                Bomba0_1?.SetDO(false);
                Bomba1_2?.SetDO(false);
                BombaSalida?.SetDO(false);
                BombaPH0?.SetDO(false);
                BombaPH1?.SetDO(false);
                BombaPH2?.SetDO(false);

                BombaEntrada?.StopTimer();
            }
            catch
            {
                BombaEntrada?.SetDO(false);
                Bomba0_1?.SetDO(false);
                Bomba1_2?.SetDO(false);
                BombaSalida?.SetDO(false);
                BombaPH0?.SetDO(false);
                BombaPH1?.SetDO(false);
                BombaPH2?.SetDO(false);
            }
        }

        // Simplificado - ya no cierra conexiones individuales
        public async static Task<bool> StopPhmeters()                    

        {
            bool a = await PHmetroEstomago.Desconectar();
            bool b = await PHmetroIntestino.Desconectar();
            bool c = await PHmetro0.Desconectar();
            bool d = await PHmetro1.Desconectar();
            bool e = await PHmetro2.Desconectar();

            return a && b && c && d && e;
        }

        public static void StopSystem()
        {
            Start_Colon = false;                            //Paramos el proceso                      

            executionAction = 0;
            Acciones = executionAction.ToString();
            MuestrasRefresco = 0;                           //Reseteamos variable de muestreo de timer de refresco
            NumeroPeriodo = 0;                              //Reseteamos NumeroPeriodo
            NumeroCiclo = 0;                                //Reseteamos NumeroCiclo
            timePaused.Reset();

            MiControlNivel0.Stop();
            MiControlNivel1.Stop();
            MiControlNivel2.Stop();

            MiControlPHEstomago.Stop();
            MiControlPHIntestino.Stop();
            MiControlPH0.Stop();
            MiControlPH1.Stop();
            MiControlPH2.Stop();

            StopEstomago();                                //Paramos el estómago
            StopIntestino();                               //Paramos el intestino            

            StopColon();
        }

        public static void DisposeEstomago()                  //Dispose de los objetos del estómago
        {
            MiControlPHEstomago?.Dispose();

            BombaCultivo?.Dispose();
            BombaPepsina?.Dispose();
            BombaHClEstomago?.Dispose();
#if FULL_INST
            Bomba_Lipasa?.Dispose();
#endif
        }

        public static void DisposeIntestino()                 //Dispose de los objetos del intestino
        {
            MiControlPHIntestino?.Dispose();

            BombaTrasvaseE_I?.Dispose();
#if FULL_INST
            Bomba_Extracto_Biliar2?.Dispose();
            Bomba_Extracto_Biliar4?.Dispose();
#endif
            BombaPancreatinaIntestino?.Dispose();
            BombaNaOHIntestino?.Dispose();
        }

        public static void DisposeColon()                     //Dispose de los objetos del colon
        {
            MiControlPH0?.Dispose();
            MiControlPH1?.Dispose();
            MiControlPH2?.Dispose();

            MiControlNivel0?.Dispose();
            MiControlNivel1?.Dispose();
            MiControlNivel2?.Dispose();

            BombaEntrada?.Dispose();
            Bomba0_1?.Dispose();
            Bomba1_2?.Dispose();
            BombaSalida?.Dispose();
            BombaPH0?.Dispose();
            BombaPH1?.Dispose();
            BombaPH2?.Dispose();
        }

        public static void DisposePhmeters()                  //Dispose de los phmetros
        {
            PHmetroEstomago?.Dispose();
            PHmetroIntestino?.Dispose();
            PHmetro0?.Dispose();
            PHmetro1?.Dispose();
            PHmetro2?.Dispose();
        }

        public static void CloseApp()
        {
            TimerT2.Stop();
            Thread.Sleep(5000);

            Start_Colon = false;

            StopEstomago();                            //Stop bombas y controles estómago
            StopIntestino();                           //Stop bombas y controles intestino
            StopColon();                               //Stop bombas y controles del colon
            StopPhmeters();                            //Close conexión con phmetros serie

            DisposeEstomago();                         //Dispose objetos estómago
            DisposeIntestino();                        //Dispose objetos intestino
            DisposeColon();                            //Dispose objetos colon
            DisposePhmeters();                         //Dispose objetos phmetros serie

            // Cerrar conexión TCP
            cliente_ph?.close();

            TimerT2.Enabled = false;
            executionAction = 0;
            Acciones = executionAction.ToString();
            MuestrasRefresco = 0;                       //Reseteamos variable de muestreo de timer de refresco
            NumeroPeriodo = 0;                          //Reseteamos NumeroPeriodo
            NumeroCiclo = 0;                            //Reseteamos NumeroCiclo            

            MessageBox.Show("PROCESO PARADO");
        }

        public static void buttonSTART_Click(bool newTrial)
        {
            TimerCheck.Start();
            if (newTrial)
            {
                if (listActions.Count > 0)
                {
                    StopSystem(); // Paramos todo por si habia algo encendido
                    recipeTracker = new RecipeTracker(0, recipeTitle, listActions, 0, 0);
                    MessageBox.Show("Proceso iniciado");
                    StartColon();
                }
                else
                {
                    if (Properties.Settings.Default.tracker.Length > 0)
                    {
                        DialogResult dialogResult = MessageBox.Show("No se ha seleccionado programa, sin embargo existe un programa interrumpido, ¿Desea reanudar el programa desde donde lo dejó? NOTA: Si lanza uno nuevo, perderá el progreso.", "Precaución", MessageBoxButtons.OKCancel);
                        if (dialogResult == DialogResult.OK)
                        {
                            recipeTracker = JsonConvert.DeserializeObject<RecipeTracker>(Properties.Settings.Default.tracker);
                            listActions = recipeTracker.Actions;
                            recipeTitle = recipeTracker.Name;
                            executionAction = recipeTracker.CurrentAction;
                            NumeroCiclo = recipeTracker.CycleNumber;
                            NumeroPeriodo = recipeTracker.TimeInSeconds;
                            RefreshGuiGeneral();
                            ResumeAbortedColon();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Programa no seleccionado");
                    }
                }
            }
            else
            {
                timePaused.Stop();
                recipeTracker = JsonConvert.DeserializeObject<RecipeTracker>(Properties.Settings.Default.tracker);
                listActions = recipeTracker.Actions;
                recipeTitle = recipeTracker.Name;
                executionAction = recipeTracker.CurrentAction;
                NumeroCiclo = recipeTracker.CycleNumber;
                NumeroPeriodo = recipeTracker.TimeInSeconds;
                RefreshGuiGeneral();
                StartColon(resume: true);
                MessageBox.Show("Proceso reanudado");
            }
        }

        private static void ResumeAbortedColon()
        {
            TimeNow = DateTime.UtcNow;
            timeStart = TimeNow.Subtract(new TimeSpan(0, 0, (int)recipeTracker.TimeInSeconds));
            timeStartCiclo = TimeNow.Subtract(new TimeSpan(0, 0, (int)recipeTracker.TimeInSeconds));
            Acciones = executionAction.ToString();

            if (FastMode)
            {
                timeNextAction = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[executionAction].time - recipeTracker.TimeInSeconds)));
                timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[listActions.Count - 1].time - recipeTracker.TimeInSeconds)));
            }
            else
            {
                timeNextAction = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[executionAction].time * 60 - recipeTracker.TimeInSeconds)));
                timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[listActions.Count - 1].time * 60 - recipeTracker.TimeInSeconds)));
            }

            LoggerDigestorSuplente = new Logger(System.Environment.CurrentDirectory, "LogDigestorSuplente", FieldsDigestorSuplente);
            LoggerColon = new Logger(System.Environment.CurrentDirectory, "LogColon", FieldsColon);

            Pause_Colon = false;
            Start_Colon = true;                                 // Empieza el proceso
        }

        private static void StartColon(bool resume = false)
        {
            if (resume) //TODO: Revisar esto, no sé si son minutos o segundos
            {
                if (FastMode)
                {
                    timeNextAction = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[executionAction].time + timePaused.Elapsed.TotalSeconds)));
                    timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[listActions.Count - 1].time + timePaused.Elapsed.TotalSeconds)));
                }
                else
                {
                    timeNextAction = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[executionAction].time * 60 + timePaused.Elapsed.TotalSeconds)));
                    timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[listActions.Count - 1].time * 60 + timePaused.Elapsed.TotalSeconds)));
                }
            }
            else
            {
                TimeNow = DateTime.UtcNow;
                timeStart = TimeNow;
                timeStartCiclo = TimeNow;
                if (FastMode)
                {
                    timeNextAction = timeStartCiclo.Add(new TimeSpan(0, 0, (int)listActions[executionAction].time));
                    timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, (int)listActions[listActions.Count - 1].time));
                }
                else
                {
                    timeNextAction = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[executionAction].time * 60)));
                    timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, (int)(listActions[listActions.Count - 1].time * 60)));
                }
            }

            LoggerDigestorSuplente = new Logger(System.Environment.CurrentDirectory, "LogDigestorSuplente", FieldsDigestorSuplente);
            LoggerColon = new Logger(System.Environment.CurrentDirectory, "LogColon", FieldsColon);

            Pause_Colon = false;
            Start_Colon = true;                                 // Empieza el proceso
        }

        public static void buttonSTOP_Click()
        {
            TimerCheck.Stop();
            Start_Colon = false;                            //Paramos el proceso
            Pause_Colon = false;
            frmDigestoryColonNew.newTrial = true;
            timePaused.Reset();

            executionAction = 0;
            Acciones = executionAction.ToString();
            MuestrasRefresco = 0;                           //Reseteamos variable de muestreo de timer de refresco
            NumeroPeriodo = 0;                              //Reseteamos NumeroPeriodo
            NumeroCiclo = 0;                                //Reseteamos NumeroCiclo

            MiControlNivel0.Stop();
            MiControlNivel1.Stop();
            MiControlNivel2.Stop();

            MiControlPHEstomago.Stop();
            MiControlPHIntestino.Stop();
            MiControlPH0.Stop();
            MiControlPH1.Stop();
            MiControlPH2.Stop();

            StopEstomago();                                //Paramos el estómago
            StopIntestino();                               //Paramos el intestino            

            StopColon();

            MessageBox.Show("PROCESO PARADO");
        }

        public static void buttonPAUSE_Click()
        {
            TimerCheck.Stop();
            timePaused.Start();
            Start_Colon = false;
            Pause_Colon = true;
            MessageBox.Show("Proceso pausado", "Alerta");
        }

        public static void buttonMODO_Click()
        {
            if(Start_Colon == false)
                FastMode = !FastMode;
            else
                MessageBox.Show("Proceso en ejecución");
        }

        public static void buttonConfigurar_Click()
        {
            if (Start_Colon == false)
            {
                frmConfiguration = new frmRecipeConfig();
                if (frmConfiguration.ShowDialog() == DialogResult.OK)
                {
                    listActions = frmConfiguration.Recipe.Actions;
                    recipeTitle = frmConfiguration.Recipe.Title;
                    frmDigestoryColonNew.newTrial = true;
                }
            }
            else
                MessageBox.Show("PROCESO EN EJECUCION");
        }

        public static void buttonBombaCultivo_Click()
        {
            BombaCultivo.SetDO(!BombaCultivo.Status);
            RefreshGuiDigestorSuplente();
        }

        public static void buttonBombaHCl_Click()
        {
            BombaHClEstomago.SetDO(!BombaHClEstomago.Status);
            RefreshGuiDigestorSuplente();
        }

        public static void buttonPepsina_Click()
        {
            BombaPepsina.SetDO(!BombaPepsina.Status);
            RefreshGuiDigestorSuplente();
        }

        public static void buttonLipasa_Click()
        {
            Bomba_Lipasa.SetDO(!Bomba_Lipasa.Status);
            RefreshGuiDigestorSuplente();
        }

        public static void buttonTrasvaseE_I_Click()
        {
            if (Bomba_Vaciado_Estomago.Simulation == false)
            {
                frmTestBombaVaciado frmTestBombaVaciado_ = new frmTestBombaVaciado(Bomba_Vaciado_Estomago, BombaTrasvaseE_I);
                frmTestBombaVaciado_.ShowDialog();
            }
            else
            {
                BombaTrasvaseE_I.SetDO(!BombaTrasvaseE_I.Status);
                RefreshGuiDigestorSuplente();
            }
        }

        public static void buttonBiliar4_Click()
        {
            Bomba_Extracto_Biliar4.SetDO(!Bomba_Extracto_Biliar4.Status);
            RefreshGuiDigestorSuplente();
        }

        public static void buttonBiliar2_Click()
        {
            Bomba_Extracto_Biliar2.SetDO(!Bomba_Extracto_Biliar2.Status);
            RefreshGuiDigestorSuplente();
        }

        public static void buttonPancreatina_Click()
        {
            BombaPancreatinaIntestino.SetDO(!BombaPancreatinaIntestino.Status);
            RefreshGuiDigestorSuplente();
        }

        public static void buttonNaOH_Click()
        {
            BombaNaOHIntestino.SetDO(!BombaNaOHIntestino.Status);
            RefreshGuiDigestorSuplente();
        }

        public static void labelTipoControlE_Click()
        {
            try
            {
                MiControlPHEstomago.ControlAcido = !MiControlPHEstomago.ControlAcido;
                Properties.Settings.Default.PHEType = MiControlPHEstomago.ControlAcido;
                Properties.Settings.Default.Save();
                RefreshGuiDigestorSuplente();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        public static void labelTipoControlI_Click()
        {
            try
            {
                MiControlPHIntestino.ControlAcido = !MiControlPHIntestino.ControlAcido;
                Properties.Settings.Default.PHIType = MiControlPHIntestino.ControlAcido;
                Properties.Settings.Default.Save();
                RefreshGuiDigestorSuplente();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        public static void buttonBombaEntrada_Click()
        {
            if (Bomba_Vaciado_Intestino.Simulation == false)
            {
                frmTestBombaVaciado frmTestBombaVaciado_ = new frmTestBombaVaciado(Bomba_Vaciado_Intestino, BombaEntrada);
                frmTestBombaVaciado_.ShowDialog();
            }
            else
            {
                BombaEntrada.SetDO(!BombaEntrada.Status);
                RefreshGuiDigestorSuplente();
                RefreshGuiColon();
            }
        }

        public static void buttonBombaPH0_Click()
        {
            BombaPH0.SetDO(!BombaPH0.Status);
            RefreshGuiColon();
        }

        public static void buttonBomba0_1_Click()
        {
            Bomba0_1.SetDO(!Bomba0_1.Status);
            RefreshGuiColon();
        }

        public static void buttonBombaPH1_Click()
        {
            BombaPH1.SetDO(!BombaPH1.Status);
            RefreshGuiColon();
        }

        public static void buttonBomba1_2_Click()
        {
            Bomba1_2.SetDO(!Bomba1_2.Status);
            RefreshGuiColon();
        }

        public static void buttonBombaPH2_Click()
        {
            BombaPH2.SetDO(!BombaPH2.Status);
            RefreshGuiColon();
        }

        public static void buttonBombaSalida_Click()
        {
            BombaSalida.SetDO(!BombaSalida.Status);
            RefreshGuiColon();
        }

        public static void labelTipoControl0_Click()
        {
            try
            {
                MiControlPH0.ControlAcido = !MiControlPH0.ControlAcido;
                Properties.Settings.Default.PH0Type = MiControlPH0.ControlAcido;
                Properties.Settings.Default.Save();
                RefreshGuiColon();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        public static void labelTipoControl1_Click()
        {
            try
            {
                MiControlPH1.ControlAcido = !MiControlPH1.ControlAcido;
                Properties.Settings.Default.PH1Type = MiControlPH1.ControlAcido;
                Properties.Settings.Default.Save();
                RefreshGuiColon();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        public static void labelTipoControl2_Click()
        {
            try
            {
                MiControlPH2.ControlAcido = !MiControlPH2.ControlAcido;
                Properties.Settings.Default.PH2Type = MiControlPH2.ControlAcido;
                Properties.Settings.Default.Save();
                RefreshGuiColon();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }
    }
}
