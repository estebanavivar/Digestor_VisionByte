using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using System.Xml;


namespace Digestor_Suplente_y_Colon
{
    public class Control
    {
        #region FIELDS frm frmDigestoryColon

        #region VARIABLES COMUNES
        private frmDigestoryColonNew frmDigestoryColonNew = null;
        private frmConfiguration frmConfiguration = null;
        public bool Start_Colon = false;        
        bool Simulacion = true;
        
        public bool AdultoNiño = true;                          //Modo adulto=true. Modo niño=false;
        public bool Modo = true;                                //Modo rápido true. Modo normal false
        int nextAction = 0;                                     //Al iniciar o acbar ciclo set a 0 (empieza por la uno)
        public string Acciones = "0";                           //string para almacenar el segundo/minuto de las acciones realizadas
        public int MuestrasRefresco = 0;                             //Variable contador para visualización de gráficas en refresco
        public int NumeroPeriodo = 0;                           //Numero de periodos de muestreo
        public int NumeroCiclo = 0;                             //Número de ciclo del proceso (1 ciclo cada 8 horas)
        List<Action> listActions = new List<Action>();
        public string tituloAcciones = "No seleccionado";
        actionsXML manageXML = new actionsXML();
        Conexions conexions;
        conexionsXML conexionsXML = new conexionsXML();

        CodeTimeChecker CTCTimerT;      //Checker del TimerT de periodo de proceso
        CodeTimeChecker CTCTimerRefresh;//Checker del Timerrefresh 
        public DateTime TimeNow;
        public DateTime timeStart;
        public DateTime timeStartCiclo;
        public DateTime timeNextAction;
        public DateTime timeFinCiclo;        
        System.Timers.Timer TimerT2 = new System.Timers.Timer(700);      
        #endregion
        
        #region DECLARACIÓN DE LOGGERS

        //Logger Digestor Suplente
        classLogger LoggerDigestorSuplente;                     //Objeto logger digestor Suplente

        string[] FieldsDigestorSuplente = new string[14];       //Array string con los 12 campos del digestor suplente a registrar

        string[] RegistroDigestorSuplenteT = new string[14];    //Array con los 12 registros del periodo de muestreo T

        //Logger Colon
        classLogger LoggerColon;                                //Objeto logger Colon

        string[] FieldsColon = new string[20];                  //Array string con los 19 campos del colon a registrar

        string[] RegistroColonT = new string[120];              //Array con los 19 registros del periodo de muestreo T

        #endregion

        #region DECLARACIÓN DE OBJETOS DIGESTOR/COLON

        //Objetos Digestor Suplente
        public Portavo PHmetroEstomago;                 //Phmetro USB Estómago
        public Portavo PHmetroIntestino;                //Phmetro USB Intestino

        public double PHE;                              //Phmetro USB Estómago
        public double PHI;                              //Phmetro USB Intestino

        public ControlPHSerie MiControlPHEstomago;      //Thread de control PHE
        public ControlPHSerie MiControlPHIntestino;     //Thread de control PHI

        public bool MiControlPHEstomago_tipo;           //Thread de control PHE
        public bool MiControlPHIntestino_tipo;          //Thread de control PHI

        public NIDO BombaCultivo;                       //Bomba de Entrada de medio al digestor suplente
        public NIDO BombaHClEstomago;                   //Bomba control PH estómago
        public NIDO BombaPepsina;                       //Bomba adición Pepsina
        public NIDO BombaTrasvaseE_I;                   //Bomba trasvase Estómago ==> Intestino
        public NIDO BombaNaOHIntestino;                 //Bomba control PH intestino
        public NIDO BombaPancreatinaIntestino;          //Bomba adición pancreatina intestino
        // Nuevas bombas del DT2 y DT3
        public NIDO Bomba_Lipasa;                       //Bomba Lipasa DT2
        public NIDO Bomba_Extracto_Biliar4;             //Bomba Extracto biliar 4%
        public NIDO Bomba_Extracto_Biliar2;             //Bomba Extracto biliar 2%
        public NIDO Bomba_Electrolitos; 

        public BombaVaciado Bomba_Vaciado_Estomago;     //Bomba control fino vaciado estómago
        public BombaVaciado Bomba_Vaciado_Intestino;    //Bomba control fino vaciado intestino

        public NIDO Vaciado_Estomago_Auto_Manual;       //Modo Auto/Manual Bomba fina vaciado estómago
        public NIDO Vaciado_Estomago_Stop_Start;        //Modo Stop/Start Bomba fina vaciado estómago
        public NIDO Vaciado_Estomago_Sentido_Giro;      //Sentido giro Bomba fina vaciado estómago
        public NIDO Vaciado_Intestino_Auto_Manual;      //Modo Auto/Manual Bomba fina vaciado intestino
        public NIDO Vaciado_Intestino_Stop_Start;       //Modo Stop/Start Bomba fina vaciado intestino
        public NIDO Vaciado_Intestino_Sentido_Giro;     //Sentido giro Bomba fina vaciado intestino

        //Objetos Colon
        public Portavo PHmetro0;                        //Phmetro USB Colon Ascendente
        public Portavo PHmetro1;                        //Phmetro USB Colon transversal
        public Portavo PHmetro2;                        //Phmetro USB Colon descendente

        public double PHC0;                             //Phmetro USB Colon Ascendente
        public double PHC1;                             //Phmetro USB Colon transversal
        public double PHC2;                             //Phmetro USB Colon descendente

        public ControlPHSerie MiControlPH0;             //Thread de control PH del tanque0 Colon Ascendente
        public ControlPHSerie MiControlPH1;             //Thread de control PH del tanque1 Colon transversal
        public ControlPHSerie MiControlPH2;             //Thread de control PH del tanque2 colon descendente

        public bool MiControlPH0_tipo;                  //Thread de control PH del tanque0 Colon Ascendente
        public bool MiControlPH1_tipo;                  //Thread de control PH del tanque1 Colon transversal
        public bool MiControlPH2_tipo;                  //Thread de control PH del tanque2 colon descendente

        public NIDI SensorNivel0;                       //Sensor nivel 0 Colon Ascendente
        public NIDI SensorNivel1;                       //Sensor nivel 1 Colon tranversal
        public NIDI SensorNivel2;                       //Sensor nivel 2 Colon descendente

        public ControlNivel MiControlNivel0;            //Thread de control Nivel del tanque0 Colon Ascendente
        public ControlNivel MiControlNivel1;            //Thread de control Nivel del tanque1 Colon transversal
        public ControlNivel MiControlNivel2;            //Thread de control Nivel del tanque2 Colon descendente

        public NIDO BombaEntrada;                       //Bomba de entrada al colon BombaVaciado intestino tension
        public NIDO Bomba0_1;                           //Bomba trasvase 0==>1
        public NIDO Bomba1_2;                           //Bomba trasvase 1==>2
        public NIDO BombaSalida;                        //Bomba salida colon
        public NIDO BombaPH0;                           //Bomba control PH0 Colon ascendente
        public NIDO BombaPH1;                           //Bomba control PH1 Colon transversal
        public NIDO BombaPH2;                           //Bomba control PH2 Colon descendente

        #endregion

        #endregion
               
        // Instanciamos las bombas y phmetros segun el archivo de deficion del equipo (pines Bombas, caracteristicas Bombas, id pHmetro...)        
        public void defineIO()
        {           
            #region INSTANCIACIÓN ACTUADORES NI

            Console.WriteLine("1 Instanciamos Actuadores NI");


            for (int i = 0; i < conexions.conexionsNI.Count; i++)
            {
                ConexionNI conexionNI = conexions.conexionsNI[i];
                switch (conexionNI.name)
                {
                    #region CASE BOMBAS ON/OFF
                    case "BombaCultivo":
                        BombaCultivo = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaHClEstomago":
                        BombaHClEstomago = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaPepsina":
                        BombaPepsina = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Bomba_Lipasa":
                        Bomba_Lipasa = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Bomba_Electrolitos":
                        Bomba_Electrolitos = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaTrasvaseE_I":
                        BombaTrasvaseE_I = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Bomba_Extracto_Biliar4":
                        Bomba_Extracto_Biliar4 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Bomba_Extracto_Biliar2":
                        Bomba_Extracto_Biliar2 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaPancreatinaIntestino":
                        BombaPancreatinaIntestino = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaNaOHIntestino":
                        BombaNaOHIntestino = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaEntrada":
                        BombaEntrada = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Bomba0_1":
                        Bomba0_1 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Bomba1_2":
                        Bomba1_2 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaSalida":
                        BombaSalida = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaPH0":
                        BombaPH0 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaPH1":
                        BombaPH1 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "BombaPH2":
                        BombaPH2 = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    #endregion

                    #region CASE BOMBAS VOLTAJE
                    case "Vaciado_Estomago_Auto_Manual":
                        Vaciado_Estomago_Auto_Manual = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Vaciado_Estomago_Stop_Start":
                        Vaciado_Estomago_Stop_Start = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Vaciado_Estomago_Sentido_Giro":
                        Vaciado_Estomago_Sentido_Giro = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Bomba_Vaciado_Estomago":
                        Bomba_Vaciado_Estomago = new BombaVaciado("Estomago", conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.line, Vaciado_Estomago_Auto_Manual, Vaciado_Estomago_Stop_Start, Vaciado_Estomago_Sentido_Giro);
                        break;
                    case "Vaciado_Intestino_Auto_Manual":
                        Vaciado_Intestino_Auto_Manual = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Vaciado_Intestino_Stop_Start":
                        Vaciado_Intestino_Stop_Start = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Vaciado_Intestino_Sentido_Giro":
                        Vaciado_Intestino_Sentido_Giro = new NIDO(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "Bomba_Vaciado_Intestino":
                        Bomba_Vaciado_Intestino = new BombaVaciado("Intestino", conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.line, Vaciado_Intestino_Auto_Manual, Vaciado_Intestino_Stop_Start, Vaciado_Intestino_Sentido_Giro);
                        break;
                    #endregion

                    #region Niveles
                    case "SensorNivel0":
                        SensorNivel0 = new NIDI(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "SensorNivel1":
                        SensorNivel1 = new NIDI(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                    case "SensorNivel2":
                        SensorNivel2 = new NIDI(conexionNI.name, conexionNI.simulacion || Simulacion, conexionNI.ni_device, conexionNI.port, conexionNI.line);
                        break;
                        #endregion
                }
            }

            for(int i=0; i < conexions.bombasVaciado.Count; i++)
            {
                BombaVaciadoCalibracion bombaVaciadoCalibracion = conexions.bombasVaciado[i];
                switch (bombaVaciadoCalibracion.name)
                {
                    case "Bomba_Vaciado_Estomago":
                        Bomba_Vaciado_Estomago.mrpm = bombaVaciadoCalibracion.mrpm;
                        Bomba_Vaciado_Estomago.nrpm = bombaVaciadoCalibracion.nrpm;
                        Bomba_Vaciado_Estomago.mcaudal = bombaVaciadoCalibracion.mcaudal;
                        Bomba_Vaciado_Estomago.ncaudal = bombaVaciadoCalibracion.ncaudal;
                        break;
                    case "Bomba_Vaciado_Intestino":
                        Bomba_Vaciado_Intestino.mrpm = bombaVaciadoCalibracion.mrpm;
                        Bomba_Vaciado_Intestino.nrpm = bombaVaciadoCalibracion.nrpm;
                        Bomba_Vaciado_Intestino.mcaudal = bombaVaciadoCalibracion.mcaudal;
                        Bomba_Vaciado_Intestino.ncaudal = bombaVaciadoCalibracion.ncaudal;
                        break;    
                }
            }

            #endregion

            #region INSTANCIA DE CONTROLES DE NIVEL

            MiControlNivel0 = new ControlNivel(Bomba0_1, SensorNivel0, 1000);
            MiControlNivel1 = new ControlNivel(Bomba1_2, SensorNivel1, 1000);
            MiControlNivel2 = new ControlNivel(BombaSalida, SensorNivel2, 1000);

            #endregion

            #region INSTANCIACIÓN DE SENSORES PHMETRO USB (ANTES SERIE)

            Console.WriteLine("3 Instanciamos Phmetros USB");

            for (int i = 0; i < conexions.conexionsUSB.Count; i++)
            {
                ConexionUSB conexionUSB = conexions.conexionsUSB[i];
                switch (conexionUSB.name)
                {
                    #region phMetros
                    case "PHmetroEstomago":
                        PHmetroEstomago = new Portavo(conexionUSB.serialNumber);
                        MiControlPHEstomago_tipo = conexionUSB.tipoControl;
                        break;
                    case "PHmetroIntestino":
                        PHmetroIntestino = new Portavo(conexionUSB.serialNumber);
                        MiControlPHIntestino_tipo = conexionUSB.tipoControl;
                        break;
                    case "PHmetro0":
                        PHmetro0 = new Portavo(conexionUSB.serialNumber);
                        MiControlPH0_tipo = conexionUSB.tipoControl;
                        break;
                    case "PHmetro1":
                        PHmetro1 = new Portavo(conexionUSB.serialNumber);
                        MiControlPH1_tipo = conexionUSB.tipoControl;
                        break;
                    case "PHmetro2":
                        PHmetro2 = new Portavo(conexionUSB.serialNumber);
                        MiControlPH2_tipo = conexionUSB.tipoControl;
                        break;
                        #endregion
                }
            }
            #endregion

            #region CONECTAR PHMETROS

            PHmetroEstomago.Conectar();
            PHmetroIntestino.Conectar();
            PHmetro0.Conectar();
            PHmetro1.Conectar();
            PHmetro2.Conectar();

            #endregion

            #region INSTANCIA CONTROLES DE PH

            MiControlPH0 = new ControlPHSerie(BombaPH0, PHmetro0, 1000, PHC0, MiControlPH0_tipo);
            MiControlPH1 = new ControlPHSerie(BombaPH1, PHmetro1, 1000, PHC1, MiControlPH1_tipo);
            MiControlPH2 = new ControlPHSerie(BombaPH2, PHmetro2, 1000, PHC2, MiControlPH2_tipo);
            MiControlPHEstomago = new ControlPHSerie(BombaHClEstomago, PHmetroEstomago, 1000, PHE, MiControlPHEstomago_tipo);
            MiControlPHIntestino = new ControlPHSerie(BombaNaOHIntestino, PHmetroIntestino, 1000, PHI, MiControlPHIntestino_tipo);
                       
            #region INSTANCIAMOS LOGGER

            FieldsDigestorSuplente[0] = "Id";
            FieldsDigestorSuplente[1] = BombaCultivo.Nombre;
            FieldsDigestorSuplente[2] = BombaHClEstomago.Nombre;
            FieldsDigestorSuplente[3] = BombaTrasvaseE_I.Nombre;
            FieldsDigestorSuplente[4] = BombaPancreatinaIntestino.Nombre;
            FieldsDigestorSuplente[5] = BombaNaOHIntestino.Nombre;
            FieldsDigestorSuplente[6] = "PHmetroEstomago";//PHmetroEstomago.Name;
            FieldsDigestorSuplente[7] = "PHmetroIntestino";//PHmetroIntestino.Name;
            FieldsDigestorSuplente[8] = "PHEref";
            FieldsDigestorSuplente[9] = "PHIref";
            FieldsDigestorSuplente[10] = "Ciclo";
            FieldsDigestorSuplente[11] = "Hora";
            FieldsDigestorSuplente[12] = BombaPepsina.Nombre;
            FieldsDigestorSuplente[13] = "Fecha";


            FieldsColon[0] = "Id";
            FieldsColon[1] = BombaEntrada.Nombre;
            FieldsColon[2] = Bomba0_1.Nombre;
            FieldsColon[3] = Bomba1_2.Nombre;
            FieldsColon[4] = BombaSalida.Nombre;
            FieldsColon[5] = BombaPH0.Nombre;
            FieldsColon[6] = BombaPH1.Nombre;
            FieldsColon[7] = BombaPH2.Nombre;
            FieldsColon[8] = SensorNivel0.Nombre;
            FieldsColon[9] = SensorNivel1.Nombre;
            FieldsColon[10] = SensorNivel2.Nombre;
            FieldsColon[11] = "Phmetro0";//PHmetro0.Name;
            FieldsColon[12] = "Phmetro1";//PHmetro1.Name;
            FieldsColon[13] = "Phmetro2";//PHmetro2.Name;
            FieldsColon[14] = "PH0ref";
            FieldsColon[15] = "PH1ref";
            FieldsColon[16] = "PH2ref";
            FieldsColon[17] = "Ciclo";
            FieldsColon[18] = "Hora";
            FieldsColon[19] = "Fecha";

            #endregion

            #endregion
        }


        public Control(frmDigestoryColonNew main)
        {
            frmDigestoryColonNew = main;

            CTCTimerT = new CodeTimeChecker("TimerT");
            CTCTimerRefresh = new CodeTimeChecker("TimerRefresh");

            #region CARGAMOS CONFIGURACIÓN DEL DIGESTOR SUPLENTE Y DEL COLON
            conexions = conexionsXML.loadXML(ClassConfig.configIOFile);
            defineIO();
            #endregion

            TimerT2.Elapsed += new ElapsedEventHandler(OnTimedEvent);// Hook up the Elapsed event for the timer.
            TimerT2.Interval = 700; // Check the action each 700 ms (dont lose any second)
            TimerT2.Start();
        }

        #region CONTROL LOOP & ACTIONS

        public void controlBombaONOFF(NIDO bombaONOFF, Instruction instruction)
        {
            // Accion de la bombaEstomago y traduccion del resto de instrucciones ON/OFF Caudal Sentido...
            if (instruction.action == "Temporizar")
                bombaONOFF.Temporizar(Convert.ToInt32(instruction.value)); //Temporización bomba alimentación
            else if (instruction.action == "Start")
            {
                bombaONOFF.SetDO(true);
            }
            else if (instruction.action == "Stop")
            {
                bombaONOFF.SetDO(false);
            }
        }

        public void controlBombaCaudal(BombaVaciado bombaCaudal, NIDO bombaTension, Instruction instruction)
        {
            // Accion de la bombaEstomago y traduccion del resto de instrucciones ON/OFF Caudal Sentido...
            if (instruction.action == "SetCaudal")
                bombaCaudal.Setcaudal(Double.Parse(instruction.value, System.Globalization.CultureInfo.InvariantCulture));        //Set del caudal inicial
            else if (instruction.action == "Start")
            {
                bombaCaudal.Start();
                bombaTension.SetDO(true);                
            }
            else if (instruction.action == "Stop")
            {
                bombaCaudal.Stop();
                bombaTension.SetDO(false);
            }
            else if (instruction.action == "Temporizar")
            {
                bombaCaudal.Temporizar(Convert.ToInt32(instruction.value)); //Temporización bomba alimentación
                bombaTension.SetDO(true);
            }
        }

        public void controlPH(ControlPHSerie controlPH, Instruction instruction, out double PHRef)
        {
            PHRef = controlPH.PHref;
            // Accion del pHmetro
            if (instruction.action == "Start")
                controlPH.Start();
            else if (instruction.action == "Stop")
                controlPH.Stop();
            else if (instruction.action == "Set")
            {
                controlPH.SetPH(Double.Parse(instruction.value, System.Globalization.CultureInfo.InvariantCulture));
                PHRef = Double.Parse(instruction.value, System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        // Funcion que convierte cada instruccion STRING[] en accion real
        public void convertAction(Action actionNow)
        {
            for (int i = 0; i < actionNow.instructions.Count; i++)
            {
                Instruction instruction = actionNow.instructions[i];
                switch (instruction.name)
                {
                    #region CASE BOMBAS ON/OFF
                    case "BombaCultivo":
                        controlBombaONOFF(BombaCultivo, instruction);
                        break;
                    case "BombaHClEstomago":
                        controlBombaONOFF(BombaHClEstomago, instruction);
                        break;
                    case "BombaTrasvaseE_I":
                        controlBombaONOFF(BombaTrasvaseE_I, instruction);
                        break;
                    case "BombaNaOHIntestino":
                        controlBombaONOFF(BombaNaOHIntestino, instruction);
                        break;
                    case "BombaPancreatinaIntestino":
                        controlBombaONOFF(BombaPancreatinaIntestino, instruction);
                        break;
                    case "BombaPepsina":
                        controlBombaONOFF(BombaPepsina, instruction);
                        break;
                    case "BombaEntrada":
                        controlBombaONOFF(BombaEntrada, instruction);
                        break;
                    case "Bomba0_1":
                        controlBombaONOFF(Bomba0_1, instruction);
                        break;
                    case "Bomba1_2":
                        controlBombaONOFF(Bomba1_2, instruction);
                        break;
                    case "BombaSalida":
                        controlBombaONOFF(BombaSalida, instruction);
                        break;
                    case "BombaPH0":
                        controlBombaONOFF(BombaPH0, instruction);
                        break;
                    case "BombaPH1":
                        controlBombaONOFF(BombaPH1, instruction);
                        break;
                    case "BombaPH2":
                        controlBombaONOFF(BombaPH2, instruction);
                        break;
                    case "Bomba_Lipasa":
                        controlBombaONOFF(Bomba_Lipasa, instruction);
                        break;
                    case "Bomba_Extracto_Biliar4":
                        controlBombaONOFF(Bomba_Extracto_Biliar4, instruction);
                        break;
                    case "Bomba_Extracto_Biliar2":
                        controlBombaONOFF(Bomba_Extracto_Biliar2, instruction);
                        break;
                    case "Bomba_Electrolitos":
                        controlBombaONOFF(Bomba_Electrolitos, instruction);
                        break;
                    #endregion

                    #region CASE BOMBAS VOLTAJE
                    case "Bomba_Vaciado_Estomago":
                        controlBombaCaudal(Bomba_Vaciado_Estomago, BombaTrasvaseE_I, instruction);
                        break;
                    case "Bomba_Vaciado_Intestino":
                        controlBombaCaudal(Bomba_Vaciado_Intestino, BombaEntrada, instruction);
                        break;
                    #endregion

                    #region phMetros
                    case "MiControlPHEstomago":
                        controlPH(MiControlPHEstomago, instruction, out PHE);
                        break;
                    case "MiControlPHIntestino":
                        controlPH(MiControlPHIntestino, instruction, out PHI);
                        break;
                    case "MiControlPH0":
                        controlPH(MiControlPH0, instruction, out PHC0);
                        break;
                    case "MiControlPH1":
                        controlPH(MiControlPH1, instruction, out PHC1);
                        break;
                    case "MiControlPH2":
                        controlPH(MiControlPH2, instruction, out PHC2);
                        break;
                    #endregion

                    #region Niveles
                    case "MiControlNivel0":
                        // Accion del pHmetro estomago
                        if (instruction.action == "Start")
                            MiControlNivel0.Start();
                        else if (instruction.action == "Stop")
                            MiControlNivel0.Stop();
                        break;

                    case "MiControlNivel1":
                        // Accion del pHmetro estomago
                        if (instruction.action == "Start")
                            MiControlNivel1.Start();
                        else if (instruction.action == "Stop")
                            MiControlNivel1.Stop();
                        break;

                    case "MiControlNivel2":
                        // Accion del pHmetro estomago
                        if (instruction.action == "Start")
                            MiControlNivel2.Start();
                        else if (instruction.action == "Stop")
                            MiControlNivel2.Stop();
                        break;
                    #endregion

                    #region Controles sistema
                    case "RESTART":
                        RESTART();
                        break;
                    case "STOP_ESTOMAGO":
                        STOP_ESTOMAGO();
                        break;
                    case "STOP_INTESTINO":
                        STOP_INTESTINO();
                        break;
                    case "STOP_COLON":
                        STOP_COLON();
                        break;
                    case "STOP_SISTEMA":
                        STOP_SISTEMA();
                        break;
                    #endregion

                    default:
                        Console.WriteLine("Default case");
                        break;
                }
            }
        }
        
        public void checkTimeChange()
        {
            // Obtenemos el tiempo en el que hay que aplicar la siguiente accion (Modo normal(false) o rapido(true) = en min o en seg)                        
            if (Modo)
                timeNextAction = timeStartCiclo.Add(new TimeSpan(0, 0, listActions[nextAction].time*2));            
            else
                timeNextAction = timeStartCiclo.Add(new TimeSpan(0, listActions[nextAction].time, 0));

            if (TimeNow >= timeNextAction)
            {                
                nextAction++;
                Acciones = nextAction.ToString();
                // Ejecutamos las instrucciones de esta accion
                convertAction(listActions[nextAction-1]);                  
            }            
        }
        
        public void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            TimeNow = DateTime.UtcNow;           //Leemos la hora en este momento

            if (Start_Colon == true)
            {
                CTCTimerT.Start();               

                NumeroPeriodo = (int)((TimeNow - timeStartCiclo).TotalSeconds); //Aumentamos el número de periodo

                checkTimeChange();

                #region REGISTRO DEL DIGESTOR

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

                try
                {
                    LoggerDigestorSuplente.AppendLineaRegistro(RegistroDigestorSuplenteT);
                }
                catch
                {
                    Console.WriteLine("LoggerDigestorSuplente NO instanciado aún");
                }

                #endregion

                #region REGISTRO DEL COLON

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

                try
                {
                    LoggerColon.AppendLineaRegistro(RegistroColonT);
                }
                catch
                {
                    Console.WriteLine("LoggerColon NO instanciado aún");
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

            PHmetroEstomago.ReadSensorPH();
            PHmetroIntestino.ReadSensorPH();
            PHmetro0.ReadSensorPH();
            PHmetro1.ReadSensorPH();
            PHmetro2.ReadSensorPH();

            SensorNivel0.ReadDI();
            SensorNivel1.ReadDI();
            SensorNivel2.ReadDI();

            #endregion

            REFRESH_GUI_GENERAL();
            REFRESH_GUI_COLON();
            REFRESH_GUI_DIGESTOR_SUPLENTE();            
        }

        #endregion

        #region METHODS

        public void CLEAR_GRAPHS()
        {
            frmDigestoryColonNew.CLEAR_GRAPHS();
        }

        public void REFRESH_GUI_GENERAL()
        {
            frmDigestoryColonNew.REFRESH_GUI_GENERAL();
        }

        public void REFRESH_GUI_DIGESTOR_SUPLENTE()     //Refresca indicadores Digestor Suplente
        {
            frmDigestoryColonNew.REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        public void REFRESH_GUI_COLON()                 //Refresca indicadores del Colon
        {
            frmDigestoryColonNew.REFRESH_GUI_COLON();
        }
        
        public void RESTART()                           //Restart de ciclo
        {
            Console.WriteLine("RESTART: NUEVO CICLO");

            CLEAR_GRAPHS();

            NumeroCiclo++;
            nextAction = 0;

            timeStartCiclo = TimeNow;
            if (Modo)
                timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, listActions[listActions.Count - 1].time));
            else
                timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, listActions[listActions.Count - 1].time, 0));
        }

        public void STOP_ESTOMAGO()                     //Para los objetos del estómago
        {
            try
            {
                MiControlPHEstomago.Stop();                 //Stop thread de control PHE

                if(BombaCultivo.Estado)                     // Condicion porque se usa la misma bomba
                    BombaCultivo.SetDO(false);                  //Stop Bomba entrada cultivo 
                BombaPepsina.SetDO(false);                  //Stop Bomba Pepsina
                BombaHClEstomago.SetDO(false);              //Stop Bomba HCl Estómago
                if (Bomba_Lipasa.Estado)                     // Condicion porque se usa la misma bomba
                    Bomba_Lipasa.SetDO(false);

                BombaCultivo.StopTemporizar();
                BombaPepsina.StopTemporizar();
            }

            catch
            {
                BombaCultivo.SetDO(false);                  //Stop Bomba entrada cultivo 
                BombaPepsina.SetDO(false);                  //Stop Bomba Pepsina
                BombaHClEstomago.SetDO(false);              //Stop Bomba HCl Estómago
            }
        }

        public void STOP_INTESTINO()                    //Para los objetos del intestino
        {
            try
            {
                MiControlPHIntestino.Stop();                //Stop thread de control PHI

                BombaTrasvaseE_I.SetDO(false);              //Stop Bomba trasvase Estómago==> Intestino
                BombaPancreatinaIntestino.SetDO(false);     //Stop Bomba adición pancreatina intestino
                BombaNaOHIntestino.SetDO(false);            //Stop Bomba control PH intestino
                Bomba_Extracto_Biliar2.SetDO(false);
                Bomba_Extracto_Biliar4.SetDO(false);
                if (Bomba_Electrolitos.Estado)                     // Condicion porque se usa la misma bomba
                    Bomba_Electrolitos.SetDO(false);

                BombaTrasvaseE_I.StopTemporizar();
                BombaPancreatinaIntestino.StopTemporizar();

            }
            catch
            {
                BombaTrasvaseE_I.SetDO(false);              //Stop Bomba trasvase Estómago==> Intestino
                BombaPancreatinaIntestino.SetDO(false);     //Stop Bomba adición pancreatina intestino
                BombaNaOHIntestino.SetDO(false);            //Stop Bomba control PH intestino
            }
        }

        public void STOP_COLON()                        //Para los objetos del colon
        {
            try
            {
                MiControlPH0.Stop();
                MiControlPH1.Stop();
                MiControlPH2.Stop();

                MiControlNivel0.Stop();
                MiControlNivel1.Stop();
                MiControlNivel2.Stop();

                BombaEntrada.SetDO(false);
                Bomba0_1.SetDO(false);
                Bomba1_2.SetDO(false);
                BombaSalida.SetDO(false);
                BombaPH0.SetDO(false);
                BombaPH1.SetDO(false);
                BombaPH2.SetDO(false);

                BombaEntrada.StopTemporizar();
            }
            catch
            {
                #region CERRAMOS TODAS LAS BOMBAS POR SI SE HAN QUEDADO ABIERTAS EN EL ÚLTIMO CONTROL

                BombaEntrada.SetDO(false);
                Bomba0_1.SetDO(false);
                Bomba1_2.SetDO(false);
                BombaSalida.SetDO(false);
                BombaPH0.SetDO(false);
                BombaPH1.SetDO(false);
                BombaPH2.SetDO(false);

                #endregion
            }
        }

        public void STOP_PHMETROS()                     //Cierra conexións serie con Phmetros
        {
            PHmetroEstomago.Desconectar();
            PHmetroIntestino.Desconectar();
            PHmetro0.Desconectar();
            PHmetro1.Desconectar();
            PHmetro2.Desconectar();
        }

        public void STOP_SISTEMA()
        {
            Start_Colon = false;                            //Paramos el proceso                      

            nextAction = 0;
            Acciones = nextAction.ToString();
            MuestrasRefresco = 0;                           //Reseteamos variable de muestreo de timer de refresco
            NumeroPeriodo = 0;                              //Reseteamos NumeroPeriodo
            NumeroCiclo = 0;                                //Reseteamos NumeroCiclo

            #region PARAR CONTROLES DE NIVEL
            MiControlNivel0.Stop();
            MiControlNivel1.Stop();
            MiControlNivel2.Stop();
            #endregion

            #region PARAR CONTROLES DE PH
            MiControlPHEstomago.Stop();
            MiControlPHIntestino.Stop();
            MiControlPH0.Stop();
            MiControlPH1.Stop();
            MiControlPH2.Stop();
            #endregion

            #region PARAMOS DIGESTOR
            STOP_ESTOMAGO();                                //Paramos el estómago
            STOP_INTESTINO();                               //Paramos el intestino            
            #endregion

            #region PARAMOS COLON
            STOP_COLON();
            #endregion

            //MessageBox.Show("PROCESO PARADO");

            //CTCTimerT.StoreTimesToFile();
            //CTCTimerRefresh.StoreTimesToFile();
        }

        public void DISPOSE_ESTOMAGO()                  //Dispose de los objetos del estómago
        {
            MiControlPHEstomago.Dispose();

            BombaCultivo.Dispose();
            BombaPepsina.Dispose();
            BombaHClEstomago.Dispose();
        }

        public void DISPOSE_INTESTINO()                 //Dispose de los objetos del intestino
        {
            MiControlPHIntestino.Dispose();

            BombaTrasvaseE_I.Dispose();
            Bomba_Extracto_Biliar2.Dispose();
            Bomba_Extracto_Biliar4.Dispose();
            BombaPancreatinaIntestino.Dispose();
            BombaNaOHIntestino.Dispose();
        }

        public void DISPOSE_COLON()                     //Dispose de los objetos del colon
        {
            MiControlPH0.Dispose();
            MiControlPH1.Dispose();
            MiControlPH2.Dispose();

            MiControlNivel0.Dispose();
            MiControlNivel1.Dispose();
            MiControlNivel2.Dispose();

            BombaEntrada.Dispose();
            Bomba0_1.Dispose();
            Bomba1_2.Dispose();
            BombaSalida.Dispose();
            BombaPH0.Dispose();
            BombaPH1.Dispose();
            BombaPH2.Dispose();
        }

        public void DISPOSE_PHMETROS()                  //Dispose de los phmetros
        {
            PHmetroEstomago.Dispose();
            PHmetroIntestino.Dispose();
            PHmetro0.Dispose();
            PHmetro1.Dispose();
            PHmetro2.Dispose();
        }

        public void CLOSE_APPLICATION()
        {
            Start_Colon = false;

            STOP_ESTOMAGO();                            //Stop bombas y controles estómago
            STOP_INTESTINO();                           //Stop bombas y controles intestino
            STOP_COLON();                               //Stop bombas y controles del colon
            STOP_PHMETROS();                            //Close conexión con phmetros serie

            DISPOSE_ESTOMAGO();                         //Dispose objetos estómago
            DISPOSE_INTESTINO();                        //Dispose objetos intestino
            DISPOSE_COLON();                            //Dispose objetos colon
            DISPOSE_PHMETROS();                         //Dispose objetos phmetros serie

            TimerT2.Enabled = false;
            nextAction = 0;
            Acciones = nextAction.ToString();
            MuestrasRefresco = 0;                       //Reseteamos variable de muestreo de timer de refresco
            NumeroPeriodo = 0;                          //Reseteamos NumeroPeriodo
            NumeroCiclo = 0;                            //Reseteamos NumeroCiclo            

            MessageBox.Show("PROCESO PARADO");
        }
        #endregion

        #region EVENTOS frmDigestoryColon
        
        #region BUTTONS GENERAL

        public void buttonSTART_Click()
        {
            STOP_SISTEMA(); // Paramos todo por si habia algo encendido

            if (listActions.Count > 0)
            {
                MessageBox.Show("PROCESO INICIADO");

                TimeNow = DateTime.UtcNow;
                timeStart = TimeNow;
                timeStartCiclo = TimeNow;
                if (Modo)
                    timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, 0, listActions[listActions.Count - 1].time * 2));
                else
                    timeFinCiclo = timeStartCiclo.Add(new TimeSpan(0, listActions[listActions.Count - 1].time, 0));

                LoggerDigestorSuplente = new classLogger(System.Environment.CurrentDirectory, "LogDigestorSuplente", FieldsDigestorSuplente);
                LoggerColon = new classLogger(System.Environment.CurrentDirectory, "LogColon", FieldsColon);

                Start_Colon = true;                                 // Empieza el proceso
            }
            else
            {
                MessageBox.Show("PROGRAMA NO SELECCIONADO");
            }
        }

        public void buttonSTOP_Click()
        {
            Start_Colon = false;                            //Paramos el proceso                      

            nextAction = 0;
            Acciones = nextAction.ToString();
            MuestrasRefresco = 0;                           //Reseteamos variable de muestreo de timer de refresco
            NumeroPeriodo = 0;                              //Reseteamos NumeroPeriodo
            NumeroCiclo = 0;                                //Reseteamos NumeroCiclo
                       
            #region PARAR CONTROLES DE NIVEL
            MiControlNivel0.Stop();
            MiControlNivel1.Stop();
            MiControlNivel2.Stop();
            #endregion

            #region PARAR CONTROLES DE PH
            MiControlPHEstomago.Stop();
            MiControlPHIntestino.Stop();
            MiControlPH0.Stop();
            MiControlPH1.Stop();
            MiControlPH2.Stop();
            #endregion
            
            #region PARAMOS DIGESTOR
            STOP_ESTOMAGO();                                //Paramos el estómago
            STOP_INTESTINO();                               //Paramos el intestino            
            #endregion

            #region PARAMOS COLON
            STOP_COLON();
            #endregion

            MessageBox.Show("PROCESO PARADO");

            //CTCTimerT.StoreTimesToFile();
            //CTCTimerRefresh.StoreTimesToFile();
        }

        public void buttonMODO_Click()
        {
            if(Start_Colon == false)
                Modo = !Modo;
            else
                MessageBox.Show("PROCESO EN EJECUCION");
        }

        public void buttonNiñoAdulto_Click()
        {
            AdultoNiño = !AdultoNiño;
        }
        
        public void buttonBloqueoC_Click()
        {

        }

        public void buttonConfigurar_Click()
        {
            if (Start_Colon == false)
            {
                frmConfiguration = new frmConfiguration(this);
                if (frmConfiguration.ShowDialog() == DialogResult.OK)
                {
                    listActions = frmConfiguration.listActions;
                    tituloAcciones = frmConfiguration.titulo;
                }
            } 
            else
                MessageBox.Show("PROCESO EN EJECUCION");    
        }
        #endregion

        #region BUTTONS DIGESTOR

        public void buttonBombaCultivo_Click()
        {
            BombaCultivo.SetDO(!BombaCultivo.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        public void buttonBombaHCl_Click()
        {
            BombaHClEstomago.SetDO(!BombaHClEstomago.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        public void buttonPepsina_Click()
        {
            BombaPepsina.SetDO(!BombaPepsina.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }
        
        public void buttonLipasa_Click()
        {
            Bomba_Lipasa.SetDO(!Bomba_Lipasa.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        public void buttonTrasvaseE_I_Click()
        {

            if (Bomba_Vaciado_Estomago.Simulacion == false)
            {
                frmTestBombaVaciado frmTestBombaVaciado_ = new frmTestBombaVaciado(Bomba_Vaciado_Estomago, BombaTrasvaseE_I); ;
                frmTestBombaVaciado_.ShowDialog();
            }
            else
            {
                BombaTrasvaseE_I.SetDO(!BombaTrasvaseE_I.Estado);
                REFRESH_GUI_DIGESTOR_SUPLENTE();
            }
        }
        public void buttonBiliar4_Click()
        {
            Bomba_Extracto_Biliar4.SetDO(!Bomba_Extracto_Biliar4.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        public void buttonBiliar2_Click()
        {
            Bomba_Extracto_Biliar2.SetDO(!Bomba_Extracto_Biliar2.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }


        public void buttonPancreatina_Click()
        {
            BombaPancreatinaIntestino.SetDO(!BombaPancreatinaIntestino.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        public void buttonNaOH_Click()
        {
            BombaNaOHIntestino.SetDO(!BombaNaOHIntestino.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        public void labelTipoControlE_Click()
        {
            try
            {
                MiControlPHEstomago.ControlAcido = !MiControlPHEstomago.ControlAcido;
                REFRESH_GUI_DIGESTOR_SUPLENTE();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        public void labelTipoControlI_Click()
        {
            try
            {
                MiControlPHIntestino.ControlAcido = !MiControlPHIntestino.ControlAcido;
                REFRESH_GUI_DIGESTOR_SUPLENTE();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        #endregion

        #region BUTTONS COLON
        public void buttonBombaEntrada_Click()
        {
            if (Bomba_Vaciado_Intestino.Simulacion == false)
            {
                frmTestBombaVaciado frmTestBombaVaciado_ = new frmTestBombaVaciado(Bomba_Vaciado_Intestino, BombaEntrada); ;
                frmTestBombaVaciado_.ShowDialog();
            }
            else
            {
                BombaEntrada.SetDO(!BombaEntrada.Estado);
                REFRESH_GUI_DIGESTOR_SUPLENTE();
                REFRESH_GUI_COLON();
            }
        }

        public void buttonBombaPH0_Click()
        {
            BombaPH0.SetDO(!BombaPH0.Estado);
            REFRESH_GUI_COLON();
        }

        public void buttonBomba0_1_Click()
        {
            Bomba0_1.SetDO(!Bomba0_1.Estado);
            REFRESH_GUI_COLON();
        }

        public void buttonBombaPH1_Click()
        {
            BombaPH1.SetDO(!BombaPH1.Estado);
            REFRESH_GUI_COLON();
        }

        public void buttonBomba1_2_Click()
        {
            Bomba1_2.SetDO(!Bomba1_2.Estado);
            REFRESH_GUI_COLON();
        }

        public void buttonBombaPH2_Click()
        {
            BombaPH2.SetDO(!BombaPH2.Estado);
            REFRESH_GUI_COLON();
        }

        public void buttonBombaSalida_Click()
        {
            BombaSalida.SetDO(!BombaSalida.Estado);
            REFRESH_GUI_COLON();
        }

        public void labelTipoControl0_Click()
        {
            try
            {
                MiControlPH0.ControlAcido = !MiControlPH0.ControlAcido;
                REFRESH_GUI_COLON();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        public void labelTipoControl1_Click()
        {
            try
            {
                MiControlPH1.ControlAcido = !MiControlPH1.ControlAcido;
                REFRESH_GUI_COLON();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        public void labelTipoControl2_Click()
        {
            try
            {
                MiControlPH2.ControlAcido = !MiControlPH2.ControlAcido;
                REFRESH_GUI_COLON();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        #endregion

        #endregion

    }
}
