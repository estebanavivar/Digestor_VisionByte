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

using NationalInstruments;              //National instruments y NIDAQ
using ZedGraph;

using System.Threading;


namespace Digestor_Suplente_y_Colon
{

    



    public partial class frmTestColon : Form
    {

        public int N=0;                             //Variable contador para botones de pruebas

        TimeSpan TimeNow;                           //Almacena tiempo en cada periodo de muestreo
        TimeSpan TimeCiclo;                         //Cada 8 horas... De momento no lo voy a usar. Accionaré Colon cuando acabe digestor...

        public int NumeroPeriodo = 0;               //Almacena el número de periodos hasta el momento
        public int NumeroCiclo = 0;                 //Almacena el número de ciclos hasta el momento

        #region DECLARACIÓN LOGGER COLON

        //Logger Colon
        classLogger LoggerColon;                                //Objeto logger Colon

        string[] FieldsColon = new string[20];                  //Array string con los 19 campos del colon a registrar

        string[] RegistroColonT = new string[120];              //Array con los 19 registros del periodo de muestreo T


        #endregion

        #region DECLARACIÓN DE OBJETOS DEL COLON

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
        //Colon
        MyZedGraph GraficaPH0;                          //Gráfica para mostrar el PH0 Colon Ascendente
        MyZedGraph GraficaPH1;                          //Gráfica para mostrar el PH1 Colon transversal
        MyZedGraph GraficaPH2;                          //Gráfica para mostrar el PH2 Colon Descendente

        #endregion



        public frmTestColon()
        {
            InitializeComponent();
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }

        private void frmTestColon_Load(object sender, EventArgs e)
        {
            buttonSTART.Enabled = true;
            buttonSTOP.Enabled = false;

           

            ConfiguracionColon.GetConfiguracion();//Cargamos configuración del colon

         
            
            #region INSTANCIACIÓN ACTUADORES NI

            Console.WriteLine("1 Instanciamos Actuadores NI");
            BombaEntrada = new NIDO("BombaEntrada", false, ConfiguracionColon.NI_DEVICE, 1, 0);
            Bomba0_1 = new NIDO("Bomba0_1", false, ConfiguracionColon.NI_DEVICE, 1, 1);
            Bomba1_2 = new NIDO("Bomba1_2", false, ConfiguracionColon.NI_DEVICE, 1, 2);
            BombaSalida = new NIDO("BombaSalida", false, ConfiguracionColon.NI_DEVICE, 1, 3);
            BombaPH0 = new NIDO("BombaPH0", false, ConfiguracionColon.NI_DEVICE, 1, 4);
            BombaPH1 = new NIDO("BombaPH1", false, ConfiguracionColon.NI_DEVICE, 1, 5);
            BombaPH2 = new NIDO("BombaPH2", false, ConfiguracionColon.NI_DEVICE, 1, 6);

            #endregion

            #region INSTANCIACIÓN SENSORES NIVEL NI
            Console.WriteLine("2 Instanciamos Sensores de Nivel NI");

            SensorNivel0 = new NIDI("SensorNivel0", false, ConfiguracionColon.NI_DEVICE, 0, 0);
            SensorNivel1 = new NIDI("SensorNivel0", false, ConfiguracionColon.NI_DEVICE, 0, 1);
            SensorNivel2 = new NIDI("SensorNivel0", false, ConfiguracionColon.NI_DEVICE, 0, 2);

            #endregion

            #region INSTANCIACIÓN DE SENSORES PHMETRO SERIE

            Console.WriteLine("3 Instanciamos Phmetros serie");

            PHmetro0 = new Phmetro("Phmetro0", ConfiguracionColon.COM_PHMETRO0, ConfiguracionColon.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);
            PHmetro1 = new Phmetro("Phmetro1", ConfiguracionColon.COM_PHMETRO1, ConfiguracionColon.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);
            PHmetro2 = new Phmetro("Phmetro2", ConfiguracionColon.COM_PHMETRO2, ConfiguracionColon.BAUDRATE, System.IO.Ports.Parity.Even, 7, System.IO.Ports.StopBits.One, System.IO.Ports.Handshake.XOnXOff);
            
            #endregion

            #region CONECTAR PHMETROS

            PHmetro0.Conectar();
            PHmetro1.Conectar();
            PHmetro2.Conectar();

            #endregion

            #region INSTANCIAMOS Controles PH

            MiControlPH0 = new ControlPHSerie(BombaPH0, PHmetro0, 1000, ConfiguracionColon.PHC0, true);
            MiControlPH1 = new ControlPHSerie(BombaPH1, PHmetro1, 1000, ConfiguracionColon.PHC1, true);
            MiControlPH2 = new ControlPHSerie(BombaPH2, PHmetro2, 1000, ConfiguracionColon.PHC2, true);

            #endregion

            #region INSTANCIA DE CONTROLES DE NIVEL

            MiControlNivel0 = new ControlNivel(Bomba0_1, SensorNivel0, 1000);
            MiControlNivel1 = new ControlNivel(Bomba1_2, SensorNivel1, 1000);
            MiControlNivel2 = new ControlNivel(BombaSalida, SensorNivel2, 1000);

            #endregion

        

            #region GENERACIÓN E INICIALIZACIÓN DE ZEDGRAPHS

            GraficaPH0 = new MyZedGraph(zedGraphControlPH0, "PH0", "time", "PH");
            GraficaPH1 = new MyZedGraph(zedGraphControlPH1, "PH1", "time", "PH");
            GraficaPH2 = new MyZedGraph(zedGraphControlPH2, "PH2", "time", "PH");

            #endregion



        }

        private void frmTestColon_FormClosed(object sender, FormClosedEventArgs e)
        {

            Console.WriteLine("Cerramos frmTestColon");


            try
            {
                #region PARAMOS Y DESINSTANCIAMOS TODOS LOS CONTROLES PARALELOS

                MiControlPH0.Stop();
                MiControlPH1.Stop();
                MiControlPH2.Stop();
                MiControlNivel0.Stop();
                MiControlNivel1.Stop();
                MiControlNivel2.Stop();

                MiControlPH0.Dispose();
                MiControlPH1.Dispose();
                MiControlPH2.Dispose();
                MiControlNivel0.Dispose();
                MiControlNivel1.Dispose();
                MiControlNivel2.Dispose();

                #endregion

                #region PARAMOS TODOS LOS ACTUADORES DEL SISTEMA

                Console.WriteLine("Paramos todos los actuadores del sistema");
                BombaEntrada.SetDO(false);
                Bomba0_1.SetDO(false);
                Bomba1_2.SetDO(false);
                BombaSalida.SetDO(false);
                BombaPH0.SetDO(false);
                BombaPH1.SetDO(false);
                BombaPH2.SetDO(false);

                #endregion

                #region DESINSTANCIAMOS TODOS LOS ACTUADORES NI DEL SISTEMA

                Console.WriteLine("Desinstanciamos todos los actuadores del sistema");

                BombaEntrada.Dispose();
                Bomba0_1.Dispose();
                Bomba1_2.Dispose();
                BombaSalida.Dispose();
                BombaPH0.Dispose();
                BombaPH1.Dispose();
                BombaPH2.Dispose();

                #endregion

                #region DESINSTANCIAMOS TODOS LOS SENSORES NI DEL SISTEMA

                Console.WriteLine("Desinstanciamos todos los sensores NI del sistema");

                SensorNivel0.Dispose();
                SensorNivel1.Dispose();
                SensorNivel2.Dispose();

                #endregion

                #region DESINSTANCIAMOS LOS PHMETROS SERIE DEL SISTEMA
                Console.WriteLine("Desinstanciamos todos los PHmetros serie del sistema");
                //Aquí estoy cerrando los puertos, pero debería desinstancias
                //Tengo que hacer la clase Idisposable
                PHmetro0.Desconectar();
                PHmetro1.Desconectar();
                PHmetro2.Desconectar();

                #endregion

            }

            catch
            {


            }

        }

        private void buttonSetBombas_Click(object sender, EventArgs e)
        {
            BombaEntrada.SetDO(true);
            Bomba0_1.SetDO(true);
            Bomba1_2.SetDO(true);
            BombaSalida.SetDO(true);
            BombaPH0.SetDO(true);
            BombaPH1.SetDO(true);
            BombaPH2.SetDO(true);

            Console.WriteLine("{0}={1}", BombaEntrada.Nombre, BombaEntrada.GetDO());
            Console.WriteLine("{0}={1}", Bomba0_1.Nombre, Bomba0_1.GetDO());
            Console.WriteLine("{0}={1}", Bomba1_2.Nombre, Bomba1_2.GetDO());
            Console.WriteLine("{0}={1}", BombaSalida.Nombre, BombaSalida.GetDO());
            Console.WriteLine("{0}={1}", BombaPH0.Nombre, BombaPH0.GetDO());
            Console.WriteLine("{0}={1}", BombaPH1.Nombre, BombaPH1.GetDO());
            Console.WriteLine("{0}={1}", BombaPH2.Nombre, BombaPH2.GetDO());

        }

        private void buttonUnSetBombas_Click(object sender, EventArgs e)
        {
            BombaEntrada.SetDO(false);
            Bomba0_1.SetDO(false);
            Bomba1_2.SetDO(false);
            BombaSalida.SetDO(false);
            BombaPH0.SetDO(false);
            BombaPH1.SetDO(false);
            BombaPH2.SetDO(false);

            Console.WriteLine("{0}={1}", BombaEntrada.Nombre, BombaEntrada.GetDO());
            Console.WriteLine("{0}={1}", Bomba0_1.Nombre, Bomba0_1.GetDO());
            Console.WriteLine("{0}={1}", Bomba1_2.Nombre, Bomba1_2.GetDO());
            Console.WriteLine("{0}={1}", BombaSalida.Nombre, BombaSalida.GetDO());
            Console.WriteLine("{0}={1}", BombaPH0.Nombre, BombaPH0.GetDO());
            Console.WriteLine("{0}={1}", BombaPH1.Nombre, BombaPH1.GetDO());
            Console.WriteLine("{0}={1}", BombaPH2.Nombre, BombaPH2.GetDO());
        }

        private void buttonReadPHs_Click(object sender, EventArgs e)
        {
            Console.WriteLine("PH {0}={1}", PHmetro0.COM, PHmetro0.ReadSensorPH());
            Console.WriteLine("Temp {0}={1}", PHmetro0.COM, PHmetro0.ReadSensorTemperature());
            Console.WriteLine("mV {0}={1}", PHmetro0.COM, PHmetro0.ReadSensorVoltajemV());
            Console.WriteLine("{0}={1}", PHmetro1.COM, PHmetro1.ReadSensorPH());
            Console.WriteLine("{0}={1}", PHmetro2.COM, PHmetro2.ReadSensorPH());

            #region GRAFICAMOS LOS PHS

            GraficaPH0.AddPoint(Convert.ToDouble(N),PHmetro0.PH);
            GraficaPH1.AddPoint(Convert.ToDouble(N), PHmetro1.PH);
            GraficaPH2.AddPoint(Convert.ToDouble(N), PHmetro2.PH);
            N++;

            #endregion
        }

        public void REFRESH_GUI_COLON()
        {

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

            GraficaPH0.AddPoint(Convert.ToDouble(N), PHmetro0.PH);
            GraficaPH1.AddPoint(Convert.ToDouble(N), PHmetro1.PH);
            GraficaPH2.AddPoint(Convert.ToDouble(N), PHmetro2.PH);

            #endregion

            #region REFRESCAMOS LABELS DE TIEMPO Y CICLOS

            labelHoraC.Text = TimeNow.ToString();
            labelNextC.Text = TimeCiclo.ToString();
            labelTC.Text = NumeroPeriodo.ToString();
            labelminutesC.Text = (Convert.ToDouble(NumeroPeriodo / 60).ToString("0.00"));
            labelCicloC.Text=NumeroCiclo.ToString();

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
                labelTipoControl0.Text = MiControlPH0.ControlAcido.ToString();
               
            }
            catch
            {
                labelTipoControl0.Text = "false";
            }

            try
            {
                labelTipoControl1.Text = MiControlPH1.ControlAcido.ToString();

            }
            catch
            {
                labelTipoControl1.Text = "false";
            }

            try
            {
                labelTipoControl2.Text = MiControlPH2.ControlAcido.ToString();

            }
            catch
            {
                labelTipoControl2.Text = "false";
            }

            #endregion













            //#region REFRESCAMOS GUI

            //labelCiclo.Text = NumeroCiclo.ToString();
            //labelT.Text = NumeroPeriodo.ToString();
            //labelminutes.Text = (Convert.ToDouble(NumeroPeriodo) / 60).ToString("0.00");
            //labelhora.Text = TimeNow.ToString();
            //labelInicioCiclo.Text = Time0.ToString();
            //labelFinCiclo.Text = Time480.ToString();

            //labelPHEref.Text = ConfiguracionDigestorSuplente.PHE.ToString();
            //GraficaPHE.AddPoint(Convert.ToDouble(NumeroPeriodo), PHmetroEstomago.PH);
            //GraficaPHI.AddPoint(Convert.ToDouble(NumeroPeriodo), PHmetroIntestino.PH);

            //#endregion

            //#region REFRESCAMOS INDICADORES ESTÓMAGO

            //labelPHE.Text = PHmetroEstomago.PH.ToString("0.00");
            //labelPHEref.Text = ConfiguracionDigestorSuplente.PHE.ToString();

            //try
            //{
            //    labelControlActivoE.Text = MiControlPHEstomago.ControlActivo.ToString();
            //}
            //catch
            //{
            //    labelControlActivoE.Text = "false";
            //}

            //try
            //{
            //    labelTipoControlE.Text = MiControlPHEstomago.ControlAcido.ToString();
            //}
            //catch
            //{
            //    labelTipoControlE.Text = "false";
            //}



            //if (BombaCultivo.Estado)
            //{
            //    buttonBombaCultivo.BackColor = Color.Orange;
            //}
            //else
            //{
            //    buttonBombaCultivo.BackColor = Color.WhiteSmoke;
            //}


            //if (BombaHClEstomago.Estado)
            //{
            //    buttonBombaHCl.BackColor = Color.Orange;
            //}
            //else
            //{
            //    buttonBombaHCl.BackColor = Color.WhiteSmoke;
            //}

            //#endregion

            //#region REFRESCAMOS INDICADORES INTESTINO

            //labelPHI.Text = PHmetroIntestino.PH.ToString("0.00");
            //labelPHIref.Text = ConfiguracionDigestorSuplente.PHI.ToString();

            //try
            //{
            //    labelControlActivoI.Text = MiControlPHIntestino.ControlActivo.ToString();
            //}
            //catch
            //{
            //    labelControlActivoI.Text = "false";
            //}

            //try
            //{
            //    labelTipoControlI.Text = MiControlPHIntestino.ControlAcido.ToString();
            //}
            //catch
            //{
            //    labelTipoControlI.Text = "false";
            //}


            //if (BombaPancreatinaIntestino.Estado)
            //{
            //    buttonPancreatina.BackColor = Color.Orange;
            //}
            //else
            //{
            //    buttonPancreatina.BackColor = Color.WhiteSmoke;
            //}

            //if (BombaNaOHIntestino.Estado)
            //{
            //    buttonNaOH.BackColor = Color.Orange;

            //}
            //else
            //{
            //    buttonNaOH.BackColor = Color.WhiteSmoke;
            //}

            //if (BombaTrasvaseE_I.Estado)
            //{
            //    buttonTrasvaseE_I.BackColor = Color.Orange;
            //}
            //else
            //{
            //    buttonTrasvaseE_I.BackColor = Color.WhiteSmoke;
            //}

            //#endregion
        }

        #region ZEDGRAPH FUNCTIONS

        private void CreateGraph(ZedGraphControl zgc)
        {
            GraphPane myPane = zgc.GraphPane;

            // Set the titles and axis labels
            myPane.Title.Text = "My Test Graph";
            myPane.XAxis.Title.Text = "X Value";
            myPane.YAxis.Title.Text = "My Y Axis";

            // Make up some data points from the Sine function
            PointPairList list = new PointPairList();
            for (double x = 0; x < 36; x++)
            {
                double y = Math.Sin(x * Math.PI / 15.0);

                list.Add(x, y);
            }

            // Generate a blue curve with circle symbols, and "My Curve 2" in the legend
            LineItem myCurve = myPane.AddCurve("My Curve", list, Color.Blue,
                                    SymbolType.Circle);

            // Fill the area under the curve with a white-red gradient at 45 degrees
            myCurve.Line.Fill = new Fill(Color.White, Color.Red, 45F);
            // Make the symbols opaque by filling them with white
            myCurve.Symbol.Fill = new Fill(Color.White);

            // Fill the axis background with a color gradient
            myPane.Chart.Fill = new Fill(Color.White, Color.LightGoldenrodYellow, 45F);

            // Fill the pane background with a color gradient
            myPane.Fill = new Fill(Color.White, Color.FromArgb(220, 220, 255), 45F);

            // Calculate the Axis Scale Ranges
            zgc.AxisChange();
        }

        private void SetSize()
        {
            //zedGraphControlPH0.Location = new Point(10, 10);
            //// Leave a small margin around the outside of the control
            //zedGraphControlPH0.Size = new Size(this.ClientRectangle.Width - 20, this.ClientRectangle.Height - 20);
        }

        #endregion

 

        private void buttonSTART_Click(object sender, EventArgs e)
        {


            buttonSTART.Enabled = false;
            buttonSTOP.Enabled = true;

            MessageBox.Show("PROCESO COLON INICIADO");

            TimeNow = DateTime.Now.TimeOfDay;           //Leemos la hora en este momento
            TimeCiclo = TimeNow.Add(new TimeSpan(0, ConfiguracionColon.REPETICION_MINUTOS, 0));

            #region LIMPIAMOS GRÁFICAS

            GraficaPH0.ClearCurve();
            GraficaPH1.ClearCurve();
            GraficaPH2.ClearCurve();

            #endregion

            #region INSTANCIAMOS NUEVO ARCHIVO LOGGER

            LoggerColon = new classLogger(System.Environment.CurrentDirectory, "LogColon", FieldsColon);

            #endregion

            #region INSTANCIAMOS THREADS DE CONTROL DE PH

            MiControlPH0 = new ControlPHSerie(BombaPH0, PHmetro0, 1000, ConfiguracionColon.PHC0, true);
            MiControlPH1 = new ControlPHSerie(BombaPH1, PHmetro1, 1000, ConfiguracionColon.PHC1, true);
            MiControlPH2 = new ControlPHSerie(BombaPH2, PHmetro2, 1000, ConfiguracionColon.PHC2, true);

            #endregion

            #region INSTANCIAMOS THREADS DE CONTROL DE NIVEL

            MiControlNivel0 = new ControlNivel(Bomba0_1, SensorNivel0, 1000);
            MiControlNivel1 = new ControlNivel(Bomba1_2, SensorNivel1, 1000);
            MiControlNivel2 = new ControlNivel(BombaSalida, SensorNivel2, 1000);

            #endregion

            #region EJECUTAMOS THREADS ED CONTROL DE PH

            MiControlPH0.Start();
            MiControlPH1.Start();
            MiControlPH2.Start();

            #endregion

            #region EJECUTAMOS THREADS DE CONTROL DE NIVEL

            MiControlNivel0.Start();
            MiControlNivel1.Start();
            MiControlNivel2.Start();

            #endregion

            #region TEMPORIZAMOS BOMBA DE ENTRADA DE MEDIO

            BombaEntrada.Temporizar(ConfiguracionColon.TEMPORIZAR_BombaEntrada);

            #endregion

            timerT.Enabled = true;
        }

        private void timerT_Tick(object sender, EventArgs e)
        {
            TimeNow = DateTime.Now.TimeOfDay;           //Leemos la hora en este momento


            #region ES HORA DE ACTIVAR LA BOMBA DE ENTRADA DE NUEVO?

            if ((Convert.ToInt64(TimeNow.Hours) == Convert.ToInt64(TimeCiclo.Hours)) && ((Convert.ToInt64(TimeNow.Minutes) == Convert.ToInt64(TimeCiclo.Minutes)) && ((Convert.ToInt64(TimeNow.Seconds) == Convert.ToInt64(TimeCiclo.Seconds)))))
            {

                TimeCiclo = TimeNow.Add(new TimeSpan(0, ConfiguracionColon.REPETICION_MINUTOS, 0));

                BombaEntrada.Temporizar(ConfiguracionColon.TEMPORIZAR_BombaEntrada);

                Console.WriteLine("Activamos BombaEntrada");

                #region aumentamos el número de  ciclos


                NumeroCiclo++;

                #endregion
            }

            #endregion

            #region LEEMOS LOS SENSORES DE LA TARJETA DE NI

            PHmetro0.ReadSensorPH();
            PHmetro1.ReadSensorPH();
            PHmetro2.ReadSensorPH();

            SensorNivel0.ReadDI();
            SensorNivel1.ReadDI();
            SensorNivel2.ReadDI();

            #endregion

            #region REGISTRO DEL PERIODO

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

            LoggerColon.AppendLineaRegistro(RegistroColonT);

            #endregion

            #region REFRESCAMOS INTERFAZ GRÁFICA

            REFRESH_GUI_COLON();

            #endregion

            #region AUMENTAMOS EN UNO EL NUMERO DE PERIODO

            N++;
            NumeroPeriodo++;

            #endregion

        }

        public void STOP_COLON()
        {
            try
            {

                #region PARAMOS EL CONTROL DE PHS

                MiControlPH0.Stop();
                MiControlPH1.Stop();
                MiControlPH2.Stop();

                #endregion

                #region PARAMOS EL CONTROL DE NIVELES

                MiControlNivel0.Stop();
                MiControlNivel1.Stop();
                MiControlNivel2.Stop();

                #endregion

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

        private void buttonSTOP_Click(object sender, EventArgs e)
        {

            timerT.Enabled = false;
            NumeroPeriodo = 0;
            NumeroCiclo = 0;

            STOP_COLON();

            //LoggerDigestorSuplente.KillStreamWriter();      //PAramos el logger de datos
            //LoggerColon.KillStreamWriter();
            

            buttonSTART.Enabled = true;
            buttonSTOP.Enabled = false;

            MessageBox.Show("PROCESO PARADO");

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

        private void buttonBloqueo_Click(object sender, EventArgs e)
        {

            groupBoxSTART_STOP_C.Enabled = !groupBoxSTART_STOP_C.Enabled;
            groupBoxHorasC.Enabled = !groupBoxHorasC.Enabled;
            groupBoxPCC.Enabled = !groupBoxPCC.Enabled;
            groupBoxConfiguracionC.Enabled = !groupBoxConfiguracionC.Enabled;
            groupBox0.Enabled = !groupBox0.Enabled;
            groupBox1.Enabled = !groupBox1.Enabled;
            groupBox2.Enabled = !groupBox2.Enabled;
            buttonBomba0_1.Enabled = !buttonBomba0_1.Enabled;
            buttonBomba1_2.Enabled = !buttonBomba1_2.Enabled;



            if (buttonBloqueoC.Text == "PANTALLA DESBLOQUEADA")
            {
                buttonBloqueoC.Text = "PANTALLA BLOQUEADA";
            }
            else
            {
                buttonBloqueoC.Text = "PANTALLA DESBLOQUEADA";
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

        private void labelControlActivo0_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    MiControlPH0.ControlActivo = !MiControlPH0.ControlActivo;
            //}
            //catch
            //{
            //    MessageBox.Show("No se puede parar/activar el control hasta que comience el proceso");
            //}

        }

        private void buttonConfigurarC_Click(object sender, EventArgs e)
        {
            ConfiguracionColon.SetConfiguracion();
            
        }

    }

   
}
