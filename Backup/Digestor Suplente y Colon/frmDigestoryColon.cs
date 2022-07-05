using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Digestor_Suplente_y_Colon
{
    public partial class frmDigestoryColon : Form
    {

        CodeTimeChecker CTCTimerT;      //Checker del TimerT de periodo de proceso
        CodeTimeChecker CTCTimerRefresh;//Checker del Timerrefresh

        #region FIELDS frm frmDigestoryColon

        #region VARIABLES COMUNES

        public bool Start_Colon = false;
        public int MuestrasRefresco = 0;                             //Variable contador para visualización de gráficas en refresco
        TimeSpan TimeCiclo;                                         //esto reo que ya no se usa Cada 8 horas... De momento no lo voy a usar. Accionaré Colon cuando acabe digestor...

        #endregion

        public bool AdultoNiño = true;                          //Modo adulto=true. Modo niño=false;
        public bool Modo = true;                                //Modo rápido true. Modo normal false
        public string Acciones = "0";                           //string para almacenar el segundo/minuto de las acciones realizadas
        public int NumeroPeriodo = 0;                           //Numero de periodos de muestreo
        public int NumeroCiclo = 0;                             //Número de ciclo del proceso (1 ciclo cada 8 horas)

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
        Phmetro PHmetroEstomago;                        //Phmetro serie Estómago
        Phmetro PHmetroIntestino;                       //Phmetro serie Intestino

        public ControlPHSerie MiControlPHEstomago;      //Thread de control PHE
        public ControlPHSerie MiControlPHIntestino;     //Thread de control PHI

        NIDO BombaCultivo;                              //Bomba de Entrada de medio al digestor suplente
        NIDO BombaHClEstomago;                          //Bomba control PH estómago
        NIDO BombaTrasvaseE_I;                          //Bomba trasvase Estómago==> Intestino
        NIDO BombaNaOHIntestino;                        //Bomba control PH intestino
        NIDO BombaPancreatinaIntestino;                 //Bomba adición pancreatina intestino
        NIDO BombaPepsina;                              //Bomba adición Pepsina

        //Objetos Colon
        Phmetro PHmetro0;                               //Phmetro serie Colon Ascendente
        Phmetro PHmetro1;                               //Phmetro serie Colon transversal
        Phmetro PHmetro2;                               //Phmetro serie Colon descendente

        public ControlPHSerie MiControlPH0;             //Thread de control PH del tanque0 Colon Ascendente
        public ControlPHSerie MiControlPH1;             //Thread de control PH del tanque1 Colon transversal
        public ControlPHSerie MiControlPH2;             //Thread de control PH del tanque2 colon descendente

        NIDI SensorNivel0;                              //Sensor nivel 0 Colon Ascendente
        NIDI SensorNivel1;                              //Sensor nivel 1 Colon tranversal
        NIDI SensorNivel2;                              //Sensor nivel 2 Colon descendente

        public ControlNivel MiControlNivel0;            //Thread de control Nivel del tanque0 Colon Ascendente
        public ControlNivel MiControlNivel1;            //Thread de control Nivel del tanque1 Colon transversal
        public ControlNivel MiControlNivel2;            //Thread de control Nivel del tanque2 Colon descendente

        NIDO BombaEntrada;                              //Bomba de entrada al colon
        NIDO Bomba0_1;                                  //Bomba trasvase 0==>1
        NIDO Bomba1_2;                                  //Bomba trasvase 1==>2
        NIDO BombaSalida;                               //Bomba salida colon
        NIDO BombaPH0;                                  //Bomba control PH0 Colon ascendente
        NIDO BombaPH1;                                  //Bomba control PH1 Colon transversal
        NIDO BombaPH2;                                  //Bomba control PH2 Colon descendente

        #endregion

        #region DECLARACIÓN DE GRÁFICAS

        //Digestor
        MyZedGraph GraficaPHE;                          //Gráfica para mostrar el PH del estómago
        MyZedGraph GraficaPHI;                          //Gráfica para mostrar el PH del intestino
        //Colon
        MyZedGraph GraficaPH0;                          //Gráfica para mostrar el PH0 Colon Ascendente
        MyZedGraph GraficaPH1;                          //Gráfica para mostrar el PH1 Colon transversal
        MyZedGraph GraficaPH2;                          //Gráfica para mostrar el PH2 Colon Descendente

        #endregion

        #region DECLARACIÓN DE TIMSPANS PARA ACCIONES

        //Estos tiempos marcan cuando se han de realizar las acciones del colon y del digestor
        TimeSpan Time0;
        TimeSpan Time5;
        TimeSpan Time20;
        TimeSpan Time40;
        TimeSpan Time60;
        TimeSpan Time90;
        TimeSpan Time120;
        TimeSpan Time480;
        TimeSpan TimeNow;

        TimeSpan TimeAccion1;
        TimeSpan TimeAccion2;
        TimeSpan TimeAccion3;
        TimeSpan TimeAccion4;
        TimeSpan TimeAccion5;
        TimeSpan TimeAccion6;
        TimeSpan TimeAccion7;
        TimeSpan TimeAccion8;

        #endregion

        #endregion

        #region CONSTRUCTOR frmDigestoryColon

        public frmDigestoryColon()
        {
            InitializeComponent();
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }

        #endregion

        #region EVENTOS frmDigestoryColon

        private void frmDigestoryColon_Load(object sender, EventArgs e)
        {
            CTCTimerT = new CodeTimeChecker("TimerT");
            CTCTimerRefresh = new CodeTimeChecker("TimerRefresh");

            this.tabControl.SelectedTab = tabPageDigestor;

            #region CARGAMOS CONFIGURACIÓN DEL DIGESTOR SUPLENTE Y DEL COLON

            if (AdultoNiño)
            {
                ConfiguracionDigestorSuplente.GetConfiguracion("DigestorSuplente");
            }
            else
            {
                ConfiguracionDigestorSuplente.GetConfiguracion("DigestorSuplenteNiño");
            }

            ConfiguracionColon.GetConfiguracion();

            #endregion

            #region INSTANCIACIÓN ACTUADORES NI

            Console.WriteLine("1 Instanciamos Actuadores NI Digestor Suplente");
            BombaCultivo = new NIDO("BombaCultivo", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 3);
            BombaHClEstomago = new NIDO("BombaHClEstomago", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 4);
            BombaTrasvaseE_I = new NIDO("BombaTrasvaseE_I", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 5);
            BombaNaOHIntestino = new NIDO("BombaNaOHIntestino", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 6);
            BombaPancreatinaIntestino = new NIDO("BombaPancreatinaIntestino", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 7);
            BombaPepsina = new NIDO("BombaPepsina", false, ConfiguracionDigestorSuplente.NI_DEVICE, 1, 7);

            Console.WriteLine("1 Instanciamos Actuadores NI Colon");
            BombaEntrada = new NIDO("BombaEntrada", false, ConfiguracionColon.NI_DEVICE, 1, 0);
            Bomba0_1 = new NIDO("Bomba0_1", false, ConfiguracionColon.NI_DEVICE, 1, 1);
            Bomba1_2 = new NIDO("Bomba1_2", false, ConfiguracionColon.NI_DEVICE, 1, 2);
            BombaSalida = new NIDO("BombaSalida", false, ConfiguracionColon.NI_DEVICE, 1, 3);
            BombaPH0 = new NIDO("BombaPH0", false, ConfiguracionColon.NI_DEVICE, 1, 4);
            BombaPH1 = new NIDO("BombaPH1", false, ConfiguracionColon.NI_DEVICE, 1, 5);
            BombaPH2 = new NIDO("BombaPH2", false, ConfiguracionColon.NI_DEVICE, 1, 6);

            Console.WriteLine("2 Instanciamos Sensores de Nivel NI");
            SensorNivel0 = new NIDI("SensorNivel0", false, ConfiguracionColon.NI_DEVICE, 0, 0);
            SensorNivel1 = new NIDI("SensorNivel1", false, ConfiguracionColon.NI_DEVICE, 0, 1);
            SensorNivel2 = new NIDI("SensorNivel2", false, ConfiguracionColon.NI_DEVICE, 0, 2);

            #endregion

            #region INSTANCIACIÓN DE SENSORES PHMETRO SERIE

            Console.WriteLine("3 Instanciamos Phmetros serie");

            PHmetroEstomago = new Phmetro("PhmetroEstomago", ConfiguracionDigestorSuplente.COM_PHMETRO_ESTOMAGO, ConfiguracionDigestorSuplente.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);
            PHmetroIntestino = new Phmetro("PhmetroIntestino", ConfiguracionDigestorSuplente.COM_PHMETRO_INTESTINO, ConfiguracionDigestorSuplente.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);
            PHmetro0 = new Phmetro("Phmetro0", ConfiguracionColon.COM_PHMETRO0, ConfiguracionColon.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);
            PHmetro1 = new Phmetro("Phmetro1", ConfiguracionColon.COM_PHMETRO1, ConfiguracionColon.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);
            PHmetro2 = new Phmetro("Phmetro2", ConfiguracionColon.COM_PHMETRO2, ConfiguracionColon.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);
            #endregion

            #region CONECTAR PHMETROS

            PHmetroEstomago.Conectar();
            PHmetroIntestino.Conectar();
            PHmetro0.Conectar();
            PHmetro1.Conectar();
            PHmetro2.Conectar();

            #endregion

            #region INSTANCIA CONTROLES DE PH

            MiControlPH0 = new ControlPHSerie(BombaPH0, PHmetro0, 1000, ConfiguracionColon.PHC0, true);
            MiControlPH1 = new ControlPHSerie(BombaPH1, PHmetro1, 1000, ConfiguracionColon.PHC1, true);
            MiControlPH2 = new ControlPHSerie(BombaPH2, PHmetro2, 1000, ConfiguracionColon.PHC2, true);
            MiControlPHEstomago = new ControlPHSerie(BombaHClEstomago, PHmetroEstomago, ConfiguracionDigestorSuplente.T, ConfiguracionDigestorSuplente.PHE0, ConfiguracionDigestorSuplente.TIPO_CONTROL_PH_ESTOMAGO);
            MiControlPHIntestino = new ControlPHSerie(BombaNaOHIntestino, PHmetroIntestino, ConfiguracionDigestorSuplente.T, ConfiguracionDigestorSuplente.PHI, ConfiguracionDigestorSuplente.TIPO_CONTROL_PH_INTESTINO);

            #region GENERACIÓN E INICIALIZACIÓN DE ZEDGRAPHS

            GraficaPHE = new MyZedGraph(zedGraphControlPHE, "PHE", "time", "PH");
            GraficaPHI = new MyZedGraph(zedGraphControlPHI, "PHI", "time", "PH");

            #endregion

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



            #endregion

            buttonMODO.Text = "MODO RÁPIDO";

            #endregion

            #region INSTANCIA DE CONTROLES DE NIVEL

            MiControlNivel0 = new ControlNivel(Bomba0_1, SensorNivel0, 1000);
            MiControlNivel1 = new ControlNivel(Bomba1_2, SensorNivel1, 1000);
            MiControlNivel2 = new ControlNivel(BombaSalida, SensorNivel2, 1000);


            #endregion

            #region ONLOAD COLON

            buttonSTART.Enabled = true;
            buttonSTOP.Enabled = false;

            #region CARGAMOS CONFIGURACIÓN DEL DIGESTOR SUPLENTE

            ConfiguracionColon.GetConfiguracion();

            #endregion

            #region INSTANCIACIÓN ACTUADORES NI


            #endregion

            #region INSTANCIACIÓN SENSORES NIVEL NI



            #endregion

            Console.WriteLine("3 Instanciamos Phmetros serie");


            #region CAMPOS COLON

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

            #region GENERACIÓN E INICIALIZACIÓN DE ZEDGRAPHS

            //CreateGraph(zedGraphControlPH0);
            //CreateGraph(zedGraphControlPH1);

            GraficaPH0 = new MyZedGraph(zedGraphControlPH0, "PH0", "time", "PH");
            GraficaPH1 = new MyZedGraph(zedGraphControlPH1, "PH1", "time", "PH");
            GraficaPH2 = new MyZedGraph(zedGraphControlPH2, "PH2", "time", "PH");

            #endregion

            #endregion

            timerRefresco.Enabled = true;
        }

        private void buttonSTART_Click(object sender, EventArgs e)
        {
            MuestrasRefresco = 0;                                    //Reseteamos variable de muestreo de timer de refresco

            #region ACCIONES START DIGESTOR SUPLENTE

            MessageBox.Show("PROCESO INICIADO");

            buttonSTART.Enabled = false;
            buttonSTOP.Enabled = true;

            #region LIMPIAMOS GRÁFICAS

            GraficaPHE.ClearCurve();                                //Limpiamos gráfica PHE
            GraficaPHI.ClearCurve();                                //Limpiamos gráfica PHI 
            GraficaPH0.ClearCurve();                                //Limpiamos gráfica PH0
            GraficaPH1.ClearCurve();                                //Limpiamos gráfica PH1
            GraficaPH2.ClearCurve();                                //Limpiamos gráfica PH2

            #endregion


            #region INSTANCIAMOS TIEMPOS DE ACCIÓN

            //Esto habrá que ponerlo en el momento que le demos a START para comenzar el proceso.
            //De momento lo dejo en el evento onload, y ya veremos donde lo metemos después
            //HAcer una función condicional. ModoRapido en segundos (Como lo que tengo debajo)
            //Modo NOrmal en minutos

            #region CARGAMOS CONFIGURACIÓN DEL DIGESTOR SUPLENTE

            if (AdultoNiño)
            {
                ConfiguracionDigestorSuplente.GetConfiguracion("DigestorSuplente");
            }
            else
            {
                ConfiguracionDigestorSuplente.GetConfiguracion("DigestorSuplenteNiño");
            }

            #endregion



            if (Modo)
            {
                Time0 = DateTime.Now.TimeOfDay;
                Time5 = Time0.Add(new TimeSpan(0, 0, 5));
                Time20 = Time0.Add(new TimeSpan(0, 0, 20));
                Time40 = Time0.Add(new TimeSpan(0, 0, 40));
                Time60 = Time0.Add(new TimeSpan(0, 0, 60));
                Time90 = Time0.Add(new TimeSpan(0, 0, 90));
                Time120 = Time0.Add(new TimeSpan(0, 0, 120));
                Time480 = Time0.Add(new TimeSpan(0, 0, 480));



                TimeAccion1 = DateTime.Now.TimeOfDay;
                TimeAccion2 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion2));
                TimeAccion3 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion3));
                TimeAccion4 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion4));
                TimeAccion5 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion5));
                TimeAccion6 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion6));
                TimeAccion7 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion7));
                TimeAccion8 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion8));
            }
            else
            {

                Time0 = DateTime.Now.TimeOfDay;
                Time5 = Time0.Add(new TimeSpan(0, 5, 0));
                Time20 = Time0.Add(new TimeSpan(0, 20, 0));
                Time40 = Time0.Add(new TimeSpan(0, 40, 0));
                Time60 = Time0.Add(new TimeSpan(0, 60, 0));
                Time90 = Time0.Add(new TimeSpan(0, 90, 0));
                Time120 = Time0.Add(new TimeSpan(0, 120, 0));
                Time480 = Time0.Add(new TimeSpan(0, 480, 0));

                TimeAccion1 = DateTime.Now.TimeOfDay;
                TimeAccion2 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion2, 0));
                TimeAccion3 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion3, 0));
                TimeAccion4 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion4, 0));
                TimeAccion5 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion5, 0));
                TimeAccion6 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion6, 0));
                TimeAccion7 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion7, 0));
                TimeAccion8 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion8, 0));

                Console.WriteLine();
            }


            #endregion


            labelHoraInicio.Text = TimeAccion1.ToString().Substring(0,8);

            LoggerDigestorSuplente = new classLogger(System.Environment.CurrentDirectory, "LogDigestorSuplente", FieldsDigestorSuplente);
            LoggerColon = new classLogger(System.Environment.CurrentDirectory, "LogColon", FieldsColon);

            Acciones = "1";
            Acciones1();


            #region COMIENZA TIMER PROCESO!!!

            timerT.Enabled = true;

            #endregion

            #endregion

        }

        private void buttonSTOP_Click(object sender, EventArgs e)
        {
            Start_Colon = false;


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

            buttonSTART.Enabled = true;
            buttonSTOP.Enabled = false;


            timerT.Enabled = false;                         //PAramos el TimerT
            NumeroPeriodo = 0;                              //Reseteamos NumeroPeriodo
            NumeroCiclo = 0;                                //Reseteamos NumeroCiclo
            //LoggerDigestorSuplente.KillStreamWriter();      //PAramos el logger de datos
            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE0;


            STOP_ESTOMAGO();                                //Paramos el estómago
            STOP_INTESTINO();                               //Paramos el intestino

            MessageBox.Show("PROCESO PARADO");

            #endregion

            #region PARAMOS COLON

            //timerT.Enabled = false;
            //NumeroPeriodo = 0;
            //NumeroCiclo = 0;

            STOP_COLON();
            //LoggerColon.KillStreamWriter();

            //buttonSTART.Enabled = true;
            //buttonSTOP.Enabled = false;

            #endregion


            //PHmetroEstomago.Desconectar();
            //PHmetroIntestino.Desconectar();
            //PHmetro0.Desconectar();
            //PHmetro1.Desconectar();
            //PHmetro2.Desconectar();

            timerT.Enabled = false;

            CTCTimerT.StoreTimesToFile();
            CTCTimerRefresh.StoreTimesToFile();
        }

        private void frmDigestoryColon_FormClosed(object sender, FormClosedEventArgs e)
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
            buttonSTART.Enabled = true;
            buttonSTOP.Enabled = false;

            timerT.Enabled = false;                         //PAramos el TimerT
            NumeroPeriodo = 0;                              //Reseteamos NumeroPeriodo
            NumeroCiclo = 0;                                //Reseteamos NumeroCiclo

            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE0;
            MessageBox.Show("PROCESO PARADO");

            timerT.Enabled = false;
            timerRefresco.Enabled = false;

        }

        private void buttonBloqueoC_Click(object sender, EventArgs e)
        {
            tabControl.Enabled = !tabControl.Enabled;


            if (buttonBloqueoC.Text == "PANTALLA DESBLOQUEADA")
            {
                buttonBloqueoC.Text = "PANTALLA BLOQUEADA";
            }
            else
            {
                buttonBloqueoC.Text = "PANTALLA DESBLOQUEADA";
            }
        }

        private void buttonBombaCultivo_Click(object sender, EventArgs e)
        {
            //BombaCultivo.Temporizar(10000);
            BombaCultivo.SetDO(!BombaCultivo.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        private void buttonBombaHCl_Click(object sender, EventArgs e)
        {
            BombaHClEstomago.SetDO(!BombaHClEstomago.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        private void buttonPepsina_Click(object sender, EventArgs e)
        {
            BombaPepsina.SetDO(!BombaPepsina.Estado);
            //BombaHClEstomago.SetDO(!BombaHClEstomago.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        private void buttonTrasvaseE_I_Click(object sender, EventArgs e)
        {
            BombaTrasvaseE_I.SetDO(!BombaTrasvaseE_I.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        private void buttonPancreatina_Click(object sender, EventArgs e)
        {
            BombaPancreatinaIntestino.SetDO(!BombaPancreatinaIntestino.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        private void buttonNaOH_Click(object sender, EventArgs e)
        {
            BombaNaOHIntestino.SetDO(!BombaNaOHIntestino.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        private void buttonBombaEntrada_Click(object sender, EventArgs e)
        {
            BombaEntrada.SetDO(!BombaEntrada.Estado);
            REFRESH_GUI_COLON();
        }

        private void buttonBombaPH0_Click(object sender, EventArgs e)
        {
            BombaPH0.SetDO(!BombaPH0.Estado);
            REFRESH_GUI_COLON();
        }

        private void buttonBomba0_1_Click(object sender, EventArgs e)
        {
            Bomba0_1.SetDO(!Bomba0_1.Estado);
            REFRESH_GUI_COLON();
        }

        private void buttonBombaPH1_Click(object sender, EventArgs e)
        {
            BombaPH1.SetDO(!BombaPH1.Estado);
            REFRESH_GUI_COLON();
        }

        private void buttonBomba1_2_Click(object sender, EventArgs e)
        {
            Bomba1_2.SetDO(!Bomba1_2.Estado);
            REFRESH_GUI_COLON();
        }

        private void buttonBombaPH2_Click(object sender, EventArgs e)
        {
            BombaPH2.SetDO(!BombaPH2.Estado);
            REFRESH_GUI_COLON();
        }

        private void buttonBombaSalida_Click(object sender, EventArgs e)
        {
            BombaSalida.SetDO(!BombaSalida.Estado);
            REFRESH_GUI_COLON();
        }

        private void buttonMODO_Click(object sender, EventArgs e)
        {
            Modo = !Modo;

            if (Modo)
            {
                buttonMODO.Text = "MODO RÁPIDO";
            }
            else
            {
                buttonMODO.Text = "MODO NORMAL";
            }
        }

        private void buttonNiñoAdulto_Click(object sender, EventArgs e)
        {
            AdultoNiño = !AdultoNiño;

            if (AdultoNiño)
            {
                buttonNiñoAdulto.Text = "ADULTO";
            }
            else
            {
                buttonNiñoAdulto.Text = "NIÑO";
            }

            if (buttonNiñoAdulto.Text == "ADULTO")
            {
                ConfiguracionDigestorSuplente.GetConfiguracion("DigestorSuplente");
            }
            else
            {
                ConfiguracionDigestorSuplente.GetConfiguracion("DigestorSuplenteNiño");
            }

            ConfiguracionColon.GetConfiguracion();


        }

        private void labelTipoControlE_Click(object sender, EventArgs e)
        {
            try
            {
                MiControlPHEstomago.ControlAcido = !MiControlPHEstomago.ControlAcido;
                labelTipoControlE.Text = MiControlPHEstomago.ControlAcido.ToString();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        private void labelTipoControl0_Click(object sender, EventArgs e)
        {
            try
            {
                MiControlPH0.ControlAcido = !MiControlPH0.ControlAcido;
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        private void labelTipoControl1_Click(object sender, EventArgs e)
        {
            try
            {
                MiControlPH1.ControlAcido = !MiControlPH1.ControlAcido;
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        private void labelTipoControl2_Click(object sender, EventArgs e)
        {
            try
            {
                MiControlPH2.ControlAcido = !MiControlPH2.ControlAcido;
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        private void labelTipoControlI_Click(object sender, EventArgs e)
        {
            try
            {
                MiControlPHIntestino.ControlAcido = !MiControlPHIntestino.ControlAcido;
                labelTipoControlI.Text = MiControlPHIntestino.ControlAcido.ToString();
            }
            catch
            {
                MessageBox.Show("No se puede cambiar el tipo de control hasta que se inicie el proceso");
            }
        }

        private void timerT_Tick(object sender, EventArgs e)
        {
            CTCTimerT.Start();


            TimeNow = DateTime.Now.TimeOfDay;           //Leemos la hora en este momento

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("/////////////////////TIMER PROCESO/////////////////////////");
            Console.WriteLine("/////////////////////Hora Actual= {0}/////////////////////////", TimeNow);


            labelAcciones.Text = Acciones_Disparos2();          //Acciones del sistema

            NumeroPeriodo++;                                    //Aumentamos el número de periodo

           
            #region REGISTRO DEL DIGESTOR

            RegistroDigestorSuplenteT[0] = NumeroPeriodo.ToString();
            RegistroDigestorSuplenteT[1] = Convert.ToInt16(BombaCultivo.GetDO()).ToString();
            RegistroDigestorSuplenteT[2] = Convert.ToInt16(BombaHClEstomago.GetDO()).ToString();
            RegistroDigestorSuplenteT[3] = Convert.ToInt16(BombaTrasvaseE_I.GetDO()).ToString();
            RegistroDigestorSuplenteT[4] = Convert.ToInt16(BombaPancreatinaIntestino.GetDO()).ToString();
            RegistroDigestorSuplenteT[5] = Convert.ToInt16(BombaNaOHIntestino.GetDO()).ToString();
            RegistroDigestorSuplenteT[6] = PHmetroEstomago.PH.ToString();
            RegistroDigestorSuplenteT[7] = PHmetroIntestino.PH.ToString();
            RegistroDigestorSuplenteT[8] = ConfiguracionDigestorSuplente.PHE.ToString();//Esto hay que cambiarlo
            RegistroDigestorSuplenteT[9] = ConfiguracionDigestorSuplente.PHI.ToString();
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
            RegistroColonT[14] = ConfiguracionColon.PHC0.ToString();
            RegistroColonT[15] = ConfiguracionColon.PHC1.ToString();
            RegistroColonT[16] = ConfiguracionColon.PHC2.ToString();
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


            CTCTimerT.Stop();
            //Console.WriteLine(CTCTimerT.GetElapsedMilliseconds());
            CTCTimerT.Reset();


        }

        private void timerRefresco_Tick(object sender, EventArgs e)
        {
            CTCTimerRefresh.Start();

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

            REFRESH_GUI_COLON();
            REFRESH_GUI_DIGESTOR_SUPLENTE();

            CTCTimerRefresh.Stop();
            //Console.WriteLine(CTCTimerRefresh.GetElapsedMilliseconds());
            CTCTimerRefresh.Reset();


        }

        #endregion

        #region METHODS

        public void CLEAR_GRAPHS()
        {
            //Digestor
            GraficaPHE.ClearCurve();
            GraficaPHI.ClearCurve();                           
            //Colon
            GraficaPH0.ClearCurve();
            GraficaPH1.ClearCurve();
            GraficaPH2.ClearCurve();                          

        }

        public void REFRESH_GUI_DIGESTOR_SUPLENTE()     //Refresca indicadores Digestor Suplente
        {
            #region REFRESCAMOS GUI

            labelCiclo.Text = NumeroCiclo.ToString();
            labelT.Text = NumeroPeriodo.ToString();
            labelminutes.Text = (Convert.ToDouble(NumeroPeriodo) / 60).ToString("0.00");
            labelhora.Text = TimeNow.ToString().Substring(0,8);
            labelInicioCiclo.Text = Time0.ToString().Substring(0, 8); ;
            labelFinCiclo.Text = Time480.ToString().Substring(0, 8); ;

            labelPHEref.Text = ConfiguracionDigestorSuplente.PHE.ToString();

            #endregion


            #region REFRESCAMOS GRÁFICAS DIGESTOR SUPLENTE

            GraficaPHE.AddPoint(Convert.ToDouble(MuestrasRefresco), PHmetroEstomago.PH);
            GraficaPHI.AddPoint(Convert.ToDouble(MuestrasRefresco), PHmetroIntestino.PH);


            #endregion


            #region REFRESCAMOS INDICADORES ESTÓMAGO

            labelPHE.Text = PHmetroEstomago.PH.ToString("0.00");
            labelPHEref.Text = ConfiguracionDigestorSuplente.PHE.ToString();
            

            try
            {
                labelControlActivoE.Text = MiControlPHEstomago.ControlActivo.ToString();
            }
            catch
            {
                labelControlActivoE.Text = "false";
            }

            try
            {
                if(MiControlPHEstomago.ControlAcido)
                {
                labelTipoControlE.Text ="ÁCIDO" ;
                }
                else
                {
                    labelTipoControlE.Text = "BÁSICO";
                }
            }
            catch
            {
                labelTipoControlE.Text = "false";
            }


            if (BombaPepsina.Estado)
            {
                buttonPepsina.BackColor = Color.Orange;
            }
            else
            {
                buttonPepsina.BackColor = Color.WhiteSmoke;
            }


            if (BombaCultivo.Estado)
            {
                buttonBombaCultivo.BackColor = Color.Orange;
            }
            else
            {
                buttonBombaCultivo.BackColor = Color.WhiteSmoke;
            }


            if (BombaHClEstomago.Estado)
            {
                buttonBombaHCl.BackColor = Color.Orange;
            }
            else
            {
                buttonBombaHCl.BackColor = Color.WhiteSmoke;
            }

            #endregion

            #region REFRESCAMOS INDICADORES INTESTINO

            labelPHI.Text = PHmetroIntestino.PH.ToString("0.00");
            labelPHIref.Text = ConfiguracionDigestorSuplente.PHI.ToString();

            try
            {
                labelControlActivoI.Text = MiControlPHIntestino.ControlActivo.ToString();
            }
            catch
            {
                labelControlActivoI.Text = "false";
            }

            try
            {
                if (MiControlPHIntestino.ControlAcido)
                {

                    labelTipoControlI.Text = "ÁCIDO";
                }
                else
                {
                    labelTipoControlI.Text = "BÁSICO";
                }
            }
            catch
            {
                labelTipoControlI.Text = "false";
            }


            if (BombaPancreatinaIntestino.Estado)
            {
                buttonPancreatina.BackColor = Color.Orange;
            }
            else
            {
                buttonPancreatina.BackColor = Color.WhiteSmoke;
            }

            if (BombaNaOHIntestino.Estado)
            {
                buttonNaOH.BackColor = Color.Orange;

            }
            else
            {
                buttonNaOH.BackColor = Color.WhiteSmoke;
            }

            if (BombaTrasvaseE_I.Estado)
            {
                buttonTrasvaseE_I.BackColor = Color.Orange;
            }
            else
            {
                buttonTrasvaseE_I.BackColor = Color.WhiteSmoke;
            }

            #endregion
        }

        public void REFRESH_GUI_COLON()                 //Refresca indicadores del Colon
        {

            labelNextC.Text = Time480.ToString().Substring(0,8);

            #region refrescamos Bombas


            if (BombaEntrada.Estado)
            {
                buttonBombaEntrada.BackColor = Color.Orange;
            }
            else
            {
                buttonBombaEntrada.BackColor = Color.WhiteSmoke;
            }


            if (BombaPH0.Estado)
            {
                buttonBombaPH0.BackColor = Color.Orange;
            }
            else
            {
                buttonBombaPH0.BackColor = Color.WhiteSmoke;
            }

            if (BombaPH1.Estado)
            {
                buttonBombaPH1.BackColor = Color.Orange;
            }
            else
            {
                buttonBombaPH1.BackColor = Color.WhiteSmoke;
            }

            if (BombaPH2.Estado)
            {
                buttonBombaPH2.BackColor = Color.Orange;
            }
            else
            {
                buttonBombaPH2.BackColor = Color.WhiteSmoke;
            }

            if (Bomba0_1.Estado)
            {
                buttonBomba0_1.BackColor = Color.Orange;
            }
            else
            {
                buttonBomba0_1.BackColor = Color.WhiteSmoke;
            }


            if (Bomba1_2.Estado)
            {
                buttonBomba1_2.BackColor = Color.Orange;
            }
            else
            {
                buttonBomba1_2.BackColor = Color.WhiteSmoke;
            }

            if (BombaSalida.Estado)
            {
                buttonBombaSalida.BackColor = Color.Orange;
            }
            else
            {
                buttonBombaSalida.BackColor = Color.WhiteSmoke;
            }

            #endregion

            #region REFRESCAMOS SENSORES DE NIVEL

            if (SensorNivel0.Estado)
            {
                buttonNivel0.BackColor = Color.Orange;
            }
            else
            {
                buttonNivel0.BackColor = Color.WhiteSmoke;
            }

            if (SensorNivel1.Estado)
            {
                buttonNivel1.BackColor = Color.Orange;
            }
            else
            {
                buttonNivel1.BackColor = Color.WhiteSmoke;
            }

            if (SensorNivel2.Estado)
            {
                buttonNivel2.BackColor = Color.Orange;
            }
            else
            {
                buttonNivel2.BackColor = Color.WhiteSmoke;
            }


            #endregion

            #region GRAFICAMOS LOS PHS

            GraficaPH0.AddPoint(Convert.ToDouble(MuestrasRefresco), PHmetro0.PH);
            GraficaPH1.AddPoint(Convert.ToDouble(MuestrasRefresco), PHmetro1.PH);
            GraficaPH2.AddPoint(Convert.ToDouble(MuestrasRefresco), PHmetro2.PH);

            #endregion

            #region REFRESCAMOS LABELS DE TIEMPO Y CICLOS

            labelHoraC.Text = TimeNow.ToString().Substring(0, 8);
            labelTC.Text = NumeroPeriodo.ToString();
            labelminutesC.Text = (Convert.ToDouble(NumeroPeriodo) / 60).ToString("0.00");
            labelCicloC.Text = NumeroCiclo.ToString();

            #endregion

            #region REFRESCAMOS INDICADORES PH

            labelPH0.Text = PHmetro0.PH.ToString("0.00");
            labelPH1.Text = PHmetro1.PH.ToString("0.00");
            labelPH2.Text = PHmetro2.PH.ToString("0.00");


            labelPH0ref.Text = ConfiguracionColon.PHC0.ToString();
            labelPH1ref.Text = ConfiguracionColon.PHC1.ToString();
            labelPH2ref.Text = ConfiguracionColon.PHC2.ToString();

            try
            {
                labelControlActivo0.Text = MiControlPH0.ControlActivo.ToString();
            }
            catch
            {
                labelControlActivo0.Text = "false";
            }

            try
            {
                labelControlActivo1.Text = MiControlPH1.ControlActivo.ToString();
            }
            catch
            {
                labelControlActivo1.Text = "false";
            }

            try
            {
                labelControlActivo2.Text = MiControlPH2.ControlActivo.ToString();
            }
            catch
            {
                labelControlActivo2.Text = "false";
            }

            try
            {
                if (MiControlPH0.ControlAcido)
                {
                    labelTipoControl0.Text = "ÁCIDO";
                }
                else
                {
                    labelTipoControl0.Text = "BÁSICO";
                }

            }
            catch
            {
                labelTipoControl0.Text = "false";
            }

            try
            {
                if (MiControlPH1.ControlAcido)
                {
                    labelTipoControl1.Text = "ÁCIDO";
                }
                else
                {
                    labelTipoControl1.Text = "BÁSICO";
                }

            }
            catch
            {
                labelTipoControl1.Text = "false";
            }

            try
            {
                if (MiControlPH2.ControlAcido)
                {
                    labelTipoControl2.Text = "ÁCIDO";
                }
                else
                {
                    labelTipoControl2.Text = "BÁSICO";
                }

            }
            catch
            {
                labelTipoControl2.Text = "false";
            }

            #endregion

        }

        public void STOP_ESTOMAGO()                     //Para los objetos del estómago
        {

            try
            {
                MiControlPHEstomago.Stop();                 //Stop thread de control PHE

                BombaCultivo.SetDO(false);                  //Stop Bomba entrada cultivo 
                BombaPepsina.SetDO(false);                  //Stop Bomba Pepsina
                BombaHClEstomago.SetDO(false);              //Stop Bomba HCl Estómago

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

        public void RESTART()                           //Restart de ciclo
        {
            Console.WriteLine("RESTART: NUEVO CICLO");

            #region INSTANCIAMOS TIEMPOS DE ACCIÓN DEL SIGUIENTE CICLO

            if (Modo)
            {
                Time0 = DateTime.Now.TimeOfDay;
                Time5 = Time0.Add(new TimeSpan(0, 0, 5));
                Time20 = Time0.Add(new TimeSpan(0, 0, 20));
                Time40 = Time0.Add(new TimeSpan(0, 0, 40));
                Time60 = Time0.Add(new TimeSpan(0, 0, 60));
                Time90 = Time0.Add(new TimeSpan(0, 0, 90));
                Time120 = Time0.Add(new TimeSpan(0, 0, 120));
                Time480 = Time0.Add(new TimeSpan(0, 0, 480));

                TimeAccion1 = DateTime.Now.TimeOfDay;
                TimeAccion2 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion2));
                TimeAccion3 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion3));
                TimeAccion4 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion4));
                TimeAccion5 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion5));
                TimeAccion6 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion6));
                TimeAccion7 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion7));
                TimeAccion8 = TimeAccion1.Add(new TimeSpan(0, 0, ConfiguracionDigestorSuplente.t_Accion8));

            }
            else
            {

                Time0 = DateTime.Now.TimeOfDay;
                Time5 = Time0.Add(new TimeSpan(0, 5, 0));
                Time20 = Time0.Add(new TimeSpan(0, 20, 0));
                Time40 = Time0.Add(new TimeSpan(0, 40, 0));
                Time60 = Time0.Add(new TimeSpan(0, 60, 0));
                Time90 = Time0.Add(new TimeSpan(0, 90, 0));
                Time120 = Time0.Add(new TimeSpan(0, 120, 0));
                Time480 = Time0.Add(new TimeSpan(0, 480, 0));

                TimeAccion1 = DateTime.Now.TimeOfDay;
                TimeAccion2 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion2, 0));
                TimeAccion3 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion3, 0));
                TimeAccion4 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion4, 0));
                TimeAccion5 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion5, 0));
                TimeAccion6 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion6, 0));
                TimeAccion7 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion7, 0));
                TimeAccion8 = TimeAccion1.Add(new TimeSpan(0, ConfiguracionDigestorSuplente.t_Accion8, 0));


            }


            #endregion

            #region ACTIVAMOS ACCIONES 1

            Acciones = "1";
            Acciones1();

            #endregion
        }

        #region ACCIONES DIGESTOR SUPLENTE

        public void Acciones1()
        {
            CLEAR_GRAPHS();

            //BombaCultivo.SetDO(!BombaCultivo.Estado);
            Console.WriteLine("Acciones1");

            if (buttonNiñoAdulto.Text == "NIÑO")
            {
                BombaPepsina.Temporizar(7200000);
            }
            else
            {
                BombaPepsina.SetDO(true);
            }
            MiControlPHEstomago.SetPH(ConfiguracionDigestorSuplente.PHE0);
            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE0;
            BombaCultivo.Temporizar(ConfiguracionDigestorSuplente.TEMPORIZAR_BombaCultivo);
            //BombaCultivo.SetDO(true);
            MiControlPHEstomago.Start();
        }
        public void Acciones2()
        {
            Console.WriteLine("Acciones2");
            MiControlPHEstomago.SetPH(ConfiguracionDigestorSuplente.PHE1);
            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE1;
        }
        public void Acciones3()
        {
            Console.WriteLine("Acciones3");
            MiControlPHEstomago.SetPH(ConfiguracionDigestorSuplente.PHE2);
            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE2;
        }
        public void Acciones4()
        {
            Console.WriteLine("Acciones4");
            MiControlPHEstomago.SetPH(ConfiguracionDigestorSuplente.PHE3);
            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE3;
        }
        public void Acciones5()
        {
            Console.WriteLine("Acciones5");
            MiControlPHEstomago.SetPH(ConfiguracionDigestorSuplente.PHE4);
            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE4;
        }
        public void Acciones6()
        {
            Console.WriteLine("Acciones6");
            MiControlPHEstomago.SetPH(ConfiguracionDigestorSuplente.PHE5);
            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE5;
        }
        public void Acciones7()
        {
            Console.WriteLine("Acciones7");
            STOP_ESTOMAGO();

            BombaPepsina.SetDO(false);
            BombaTrasvaseE_I.Temporizar(ConfiguracionDigestorSuplente.TEMPORIZAR_BombaTrasvaseE_I);
            MiControlPHIntestino.Start();
            BombaPancreatinaIntestino.Temporizar(ConfiguracionDigestorSuplente.TEMPORIZAR_BombaPancreatinaIntestino);
        }
        public void Acciones8()
        {
            Console.WriteLine("Acciones8");
            STOP_INTESTINO();
            NumeroCiclo++;
            RESTART();

            //AQUÍ TENEMOS QUE GENERAR UN EVENTO QUE DE LA SEÑAL DE COMIENZO DEL COLON!!!!

            Console.WriteLine("FIN");
        }

        public string Acciones_Disparos2()
        {
            //TimeNow=5m


            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion1.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion1.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion1.Seconds)))))
            {
                Acciones1();
                Acciones = "1";
            }

            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion2.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion2.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion2.Seconds)))))
            {
                this.tabControl.SelectedTab = tabPageDigestor;
                Acciones2();
                Acciones = "2";
            }

            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion3.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion3.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion3.Seconds)))))
            {
                Acciones3();
                Acciones = "3";
            }

            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion4.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion4.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion4.Seconds)))))
            {
                Acciones4();
                Acciones = "4";
            }

            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion5.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion5.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion5.Seconds)))))
            {
                Acciones5();
                Acciones = "5";
            }

            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion6.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion6.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion6.Seconds)))))
            {
                Acciones6();
                Acciones = "6";
            }

            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion7.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion7.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion7.Seconds)))))
            {
                Acciones7();
                Acciones = "7";
            }

            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion8.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion8.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion8.Seconds)))))
            {
                Acciones8();
                Acciones = "8";



                this.tabControl.SelectedTab = tabPageColon;

                buttonSTART.Enabled = false;
                buttonSTOP.Enabled = true;

                TimeNow = DateTime.Now.TimeOfDay;           //Leemos la hora en este momento
                TimeCiclo = TimeNow.Add(new TimeSpan(0, ConfiguracionColon.REPETICION_MINUTOS, 0));

                #region TEMPORIZAMOS ENTRADA DE MEDIO AL COLON

                BombaEntrada.Temporizar(ConfiguracionColon.TEMPORIZAR_BombaEntrada);
                Console.WriteLine("Activamos BombaEntrada");
                #endregion

                #region EJECUTAMOS THREADS DE CONTROL DE PH

                MiControlPH0.Start();
                MiControlPH1.Start();
                MiControlPH2.Start();

                #endregion

                #region EJECUTAMOS THREADS DE CONTROL DE NIVEL

                MiControlNivel0.Start();
                MiControlNivel1.Start();
                MiControlNivel2.Start();

                #endregion

            }

            return Acciones;

        }

        #endregion

        #endregion

    }
}
