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

namespace Digestor_Suplente_y_Colon
{
    public partial class frmTestDigestorSuplente : Form
    {

        #region FIELDS frm frmTestColon

        public int MuestrasRefresco = 0;                    //Variable contador para visualización de gráficas en refresco
        public bool AdultoNiño = true;                      //Modo adulto=true. Modo niño=false;
        public bool Modo = true;                            //Modo rápido true. Modo normal false
        public string Acciones="0";                         //string para almacenar el segundo/minuto de las acciones realizadas
        public int NumeroPeriodo=0;                         //Numero de periodos de muestreo
        public int NumeroCiclo=0;                           //Número de ciclo del proceso (1 ciclo cada 8 horas)

       

        #region DECLARACIÓN DE LOGGERS
        //Logger Digestor Suplente
        classLogger LoggerDigestorSuplente;                     //Objeto logger digestor Suplente

        string[] FieldsDigestorSuplente = new string[14];       //Array string con los 12 campos del digestor suplente a registrar

        string[] RegistroDigestorSuplenteT = new string[14];    //Array con los 12 registros del periodo de muestreo T

        #endregion

        #region DECLARACIÓN DE OBJETOS DIGESTOR SUPLENTE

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

        #endregion

        #region DECLARACIÓN DE GRÁFICAS

        MyZedGraph GraficaPHE;          //Gráfica para mostrar el PH del estómago
        MyZedGraph GraficaPHI;          //Gráfica para mostrar el PH del intestino

        #endregion

        #region DECLARACIÓN DE TIMESPANS PARA ACCIONES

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

        #region CONSTRUCTOR

        public frmTestDigestorSuplente()
        {
            InitializeComponent();
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }

        #endregion

        #region EVENTOS

        private void frmTestDigestorSuplente_Load(object sender, EventArgs e)
        {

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

            #region INSTANCIACIÓN ACTUADORES NI

            Console.WriteLine("1 Instanciamos Actuadores NI");
            BombaCultivo = new NIDO("BombaCultivo", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 3);
            BombaHClEstomago = new NIDO("BombaHClEstomago", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 4);
            BombaTrasvaseE_I = new NIDO("BombaTrasvaseE_I", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 5);
            BombaNaOHIntestino = new NIDO("BombaNaOHIntestino", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 6);
            BombaPancreatinaIntestino = new NIDO("BombaPancreatinaIntestino", false, ConfiguracionDigestorSuplente.NI_DEVICE, 0, 7);
            BombaPepsina = new NIDO("BombaPepsina", false, ConfiguracionDigestorSuplente.NI_DEVICE, 1, 7);

            #endregion

            #region INSTANCIACIÓN DE SENSORES PHMETRO SERIE

            Console.WriteLine("3 Instanciamos Phmetros serie");
            PHmetroEstomago = new Phmetro("PhmetroEstomago", ConfiguracionDigestorSuplente.COM_PHMETRO_ESTOMAGO, ConfiguracionDigestorSuplente.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);
            PHmetroIntestino = new Phmetro("PhmetroIntestino", ConfiguracionDigestorSuplente.COM_PHMETRO_INTESTINO, ConfiguracionDigestorSuplente.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);

            #endregion

            #region CONECTAR PHMETROS

            PHmetroEstomago.Conectar();
            PHmetroIntestino.Conectar();

            #endregion

            #region INSTANCIA DE CONTROLES DE PH

            MiControlPHEstomago = new ControlPHSerie(BombaHClEstomago, PHmetroEstomago, ConfiguracionDigestorSuplente.T, ConfiguracionDigestorSuplente.PHE0, ConfiguracionDigestorSuplente.TIPO_CONTROL_PH_ESTOMAGO);
            MiControlPHIntestino = new ControlPHSerie(BombaNaOHIntestino, PHmetroIntestino, ConfiguracionDigestorSuplente.T, ConfiguracionDigestorSuplente.PHI, ConfiguracionDigestorSuplente.TIPO_CONTROL_PH_INTESTINO);

            #endregion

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

            timerRefresco.Enabled = true;

        }

        private void frmTestDigestorSuplente_FormClosed(object sender, FormClosedEventArgs e)
        {
            STOP_ESTOMAGO();                            //Stop bombas y controles estómago
            STOP_INTESTINO();                           //Stop bombas y controles intestino

            STOP_PHMETROS();                            //Close conexión con phmetros serie

            DISPOSE_ESTOMAGO();                         //Dispose objetos estómago
            DISPOSE_INTESTINO();                        //Dispose objetos intestino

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

        private void timerT_Tick(object sender, EventArgs e)
        {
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
        }

        private void timerRefresco_Tick(object sender, EventArgs e)
        {

            Console.WriteLine("Timer Refresco");

            MuestrasRefresco = MuestrasRefresco + 1;

            #region REFRESCAMOS GUI

            labelCiclo.Text = NumeroCiclo.ToString();
            labelT.Text = NumeroPeriodo.ToString();
            labelminutes.Text = (Convert.ToDouble(NumeroPeriodo) / 60).ToString("0.00");
            labelhora.Text = TimeNow.ToString().Substring(0,8);
            labelInicioCiclo.Text = Time0.ToString().Substring(0, 8);
            labelFinCiclo.Text = Time480.ToString().Substring(0, 8);

            labelPHEref.Text = ConfiguracionDigestorSuplente.PHE.ToString();

            #endregion


            #region LECTURA PHMETROS

            PHmetroEstomago.ReadSensorPH();
            PHmetroIntestino.ReadSensorPH();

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
                if (MiControlPHEstomago.ControlAcido)
                {
                    labelTipoControlE.Text = "ÁCIDO";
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

        private void buttonSTART_Click(object sender, EventArgs e)
        {
            MuestrasRefresco = 0;                                    //Reseteamos variable de muestreo de timer de refresco

            MessageBox.Show("PROCESO INICIADO");

            buttonSTART.Enabled = false;
            buttonSTOP.Enabled = true;

            #region LIMPIAMOS GRÁFICAS

            GraficaPHE.ClearCurve();
            GraficaPHI.ClearCurve();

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

            labelHoraInicio.Text = TimeAccion1.ToString().Substring(0, 8) ;
            LoggerDigestorSuplente = new classLogger(System.Environment.CurrentDirectory, "LogDigestorSuplente", FieldsDigestorSuplente);

            Acciones = "1";
            Acciones1();

            #region COMIENZA TIMER PROCESO!!!

            timerT.Enabled = true;

            #endregion


        }

        private void buttonSTOP_Click(object sender, EventArgs e)
        {


            buttonSTART.Enabled = true;
            buttonSTOP.Enabled = false;


            timerT.Enabled = false;                         //PAramos el TimerT
            NumeroPeriodo = 0;                              //Reseteamos NumeroPeriodo
            NumeroCiclo = 0;                                //Reseteamos NumeroCiclo
            //LoggerDigestorSuplente.KillStreamWriter();      //PAramos el logger de datos
            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE0;


            STOP_ESTOMAGO();                                //Paramos el estómago
            STOP_INTESTINO();                               //Paramos el intestino

            PHmetroEstomago.Dispose();
            PHmetroIntestino.Dispose();

            MessageBox.Show("PROCESO PARADO");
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

        }

        private void buttonBloqueo_Click(object sender, EventArgs e)
        {

            groupboxSTARTSTOP.Enabled = !groupboxSTARTSTOP.Enabled;
            groupBoxEstomago.Enabled = !groupBoxEstomago.Enabled;
            groupBoxIntestino.Enabled = !groupBoxIntestino.Enabled;
            groupBoxAcciones.Enabled = !groupBoxAcciones.Enabled;
            groupBoxPC.Enabled = !groupBoxPC.Enabled;
            groupBoxConfiguracion.Enabled = !groupBoxConfiguracion.Enabled;
            groupBoxHoras.Enabled = !groupBoxHoras.Enabled;
            buttonTrasvaseE_I.Enabled = !buttonTrasvaseE_I.Enabled;

            if (buttonBloqueo.Text == "PANTALLA DESBLOQUEADA")
            {
                buttonBloqueo.Text = "PANTALLA BLOQUEADA";
            }
            else
            {
                buttonBloqueo.Text = "PANTALLA DESBLOQUEADA";
            }

        }

        private void buttonBombaCultivo_Click(object sender, EventArgs e)
        {
            BombaCultivo.SetDO(!BombaCultivo.Estado);
            REFRESH_GUI_DIGESTOR_SUPLENTE();
        }

        private void buttonBombaHCl_Click(object sender, EventArgs e)
        {
            BombaHClEstomago.SetDO(!BombaHClEstomago.Estado);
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


        #endregion

        #region METHODS

        public string Acciones_Disparos2()              //Realiza acciones que correspondan según la hora
        {
            //TimeNow=5m


            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion1.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion1.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion1.Seconds)))))
            {
                Acciones1();
                Acciones = "1";
            }

            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeAccion2.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeAccion2.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeAccion2.Seconds)))))
            {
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
            }

            return Acciones;

        }

        #region ACCIONES DIGESTOR SUPLENTE

        public void Acciones1()
        {
            //BombaCultivo.SetDO(!BombaCultivo.Estado);
            Console.WriteLine("Acciones1");
            BombaPepsina.SetDO(true);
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

        #endregion

        public void RESTART()                           //Reinicia proceso
        {

            Console.WriteLine("RESTART");


            #region INSTANCIAMOS TIEMPOS DE ACCIÓN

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


            #region INSTANCIAMOS THREADS DE CONTROL DE PH DE ESTÓMAGO E INTESTINO

            ConfiguracionDigestorSuplente.PHE = ConfiguracionDigestorSuplente.PHE0;

     
            #endregion


            Acciones = "1";

            Acciones1();

        }

        public void STOP_ESTOMAGO()                     //Para los objetos del estómago
        {

            try
            {
                MiControlPHEstomago.Stop();                 //Stop thread de control PHE

                BombaCultivo.SetDO(false);                  //Stop Bomba entrada cultivo 
                BombaPepsina.SetDO(false);                  //Stop Bomba Pepsina
                BombaHClEstomago.SetDO(false);              //Stop Bomba HCl Estómago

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

            }
            catch
            {
                BombaTrasvaseE_I.SetDO(false);              //Stop Bomba trasvase Estómago==> Intestino
                BombaPancreatinaIntestino.SetDO(false);     //Stop Bomba adición pancreatina intestino
                BombaNaOHIntestino.SetDO(false);            //Stop Bomba control PH intestino
            }


        }

        public void STOP_PHMETROS()                     //Cierra conexións serie con Phmetros
        {
            PHmetroEstomago.Desconectar();
            PHmetroIntestino.Desconectar();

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

        public void DISPOSE_PHMETROS()                  //Dispose de los phmetros
        {
            PHmetroEstomago.Dispose();
            PHmetroIntestino.Dispose();

        }

        public void REFRESH_GUI_DIGESTOR_SUPLENTE()
        {
            #region REFRESCAMOS GUI

            labelCiclo.Text = NumeroCiclo.ToString();
            labelT.Text = NumeroPeriodo.ToString();
            labelminutes.Text = (Convert.ToDouble(NumeroPeriodo) / 60).ToString("0.00");
            labelhora.Text = TimeNow.ToString();
            labelInicioCiclo.Text = Time0.ToString();
            labelFinCiclo.Text = Time480.ToString();

            labelPHEref.Text = ConfiguracionDigestorSuplente.PHE.ToString();
            GraficaPHE.AddPoint(Convert.ToDouble(NumeroPeriodo), PHmetroEstomago.PH);
            GraficaPHI.AddPoint(Convert.ToDouble(NumeroPeriodo), PHmetroIntestino.PH);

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
                labelTipoControlE.Text = MiControlPHEstomago.ControlAcido.ToString();
            }
            catch
            {
                labelTipoControlE.Text = "false";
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
                labelTipoControlI.Text = MiControlPHIntestino.ControlAcido.ToString();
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


        #endregion

    }
}
