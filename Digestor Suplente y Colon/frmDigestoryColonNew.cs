using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digestor_Suplente_y_Colon
{
    public partial class frmDigestoryColonNew : Form
    {
        Control control;
        bool bloqueo = false;
        #region DECLARACIÓN DE GRÁFICAS 
        // SE DECLARAN Y ACTUALIZAN EN EL FORM

        //Digestor
        MyZedGraph GraficaPHE;                          //Gráfica para mostrar el PH del estómago
        MyZedGraph GraficaPHI;                          //Gráfica para mostrar el PH del intestino
        //Colon
        MyZedGraph GraficaPH0;                          //Gráfica para mostrar el PH0 Colon Ascendente
        MyZedGraph GraficaPH1;                          //Gráfica para mostrar el PH1 Colon transversal
        MyZedGraph GraficaPH2;                          //Gráfica para mostrar el PH2 Colon Descendente

        #endregion

        public frmDigestoryColonNew()
        {
            InitializeComponent();
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            ClassConfig.loadConfig();

            control = new Control(this);
            #region GENERACIÓN E INICIALIZACIÓN DE ZEDGRAPHS

            GraficaPHE = new MyZedGraph(zedGraphControlPHE, "PHE", "time", "PH");
            GraficaPHI = new MyZedGraph(zedGraphControlPHI, "PHI", "time", "PH");
            
            GraficaPH0 = new MyZedGraph(zedGraphControlPH0, "PH0", "time", "PH");
            GraficaPH1 = new MyZedGraph(zedGraphControlPH1, "PH1", "time", "PH");
            GraficaPH2 = new MyZedGraph(zedGraphControlPH2, "PH2", "time", "PH");

            #endregion
        }

        #region REFRESH GUI

        public void refreshButton(Button button, bool estate)
        {
            if (estate)
                button.BackColor = Color.Orange;
            else
                button.BackColor = Color.WhiteSmoke;
        }

        public void REFRESH_GUI_GENERAL()
        {
            this.BeginInvoke((MethodInvoker)(() =>
            {
                #region REFRESCAMOS GUI

                if(control.Start_Colon)
                    labelProgSelccionado.Text = "Ejecutando: " + control.tituloAcciones;
                else
                    labelProgSelccionado.Text = "Programa: " + control.tituloAcciones;

                labelAcciones.Text = control.Acciones;
                labelCiclo.Text = control.NumeroCiclo.ToString();
                labelT.Text = control.NumeroPeriodo.ToString();
                labelminutes.Text = (Convert.ToDouble(control.NumeroPeriodo) / 60).ToString("0.00");
                
                // Pasamos la hora UTC a LOCAL
                labelhora.Text = control.TimeNow.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8);
                labelHoraInicio.Text = control.timeStart.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8);        //Variable para inicio global del start aunque lleve X ciclos
                labelInicioCiclo.Text = control.timeStartCiclo.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8);
                labelNextAccion.Text = control.timeNextAction.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8); 
                labelFinCiclo.Text = control.timeFinCiclo.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8);

                //if (control.Start_Colon)
                //{
                //    buttonSTART.Enabled = false;
                //    buttonSTOP.Enabled = true;
                //}
                //else
                //{
                //    buttonSTART.Enabled = true;
                //    buttonSTOP.Enabled = false;
                //}
                if (control.Start_Colon)
                {
                    pictureBoxSTARTSTOP.Image = Properties.Resources.icons8_toggle_on_240;
                }
                else
                {
                    pictureBoxSTARTSTOP.Image = Properties.Resources.icons8_toggle_off_240;
                }

                if (control.Modo)
                {
                    //buttonMODO.Text = "MODO RÁPIDO";
                    pictureBoxMODO.Image = Properties.Resources.icons8_exercise_80;
                }
                else
                {
                    //buttonMODO.Text = "MODO NORMAL";
                    pictureBoxMODO.Image = Properties.Resources.icons8_walking_80;
                }

                //if (control.AdultoNiño)
                //{
                //    buttonNiñoAdulto.Text = "ADULTO";
                //}
                //else
                //{
                //    buttonNiñoAdulto.Text = "NIÑO";
                //}
                #endregion
            }));
            
        }

        public void REFRESH_GUI_DIGESTOR_SUPLENTE()     //Refresca indicadores Digestor Suplente
        {
            this.BeginInvoke((MethodInvoker)(() =>
            {
                #region REFRESCAMOS INDICADORES ESTÓMAGO

                labelPHE.Text = control.PHmetroEstomago.PH.ToString("0.00");
                labelPHEref.Text = control.PHE.ToString();

                labelVaciadoE_V.Text = control.Bomba_Vaciado_Estomago.voltaje.ToString("0.00");
                labelVaciadoE_RPM.Text = control.Bomba_Vaciado_Estomago.rpm.ToString("0.00");
                labelVaciadoE_Q.Text = control.Bomba_Vaciado_Estomago.caudal.ToString("0.00");

                try
                {
                    labelControlActivoE.Text = control.MiControlPHEstomago.ControlActivo.ToString();
                }
                catch
                {
                    labelControlActivoE.Text = "false";
                }

                try
                {
                    if (control.MiControlPHEstomago.ControlAcido)
                        labelTipoControlE.Text = "ÁCIDO";
                    else
                        labelTipoControlE.Text = "BÁSICO";
                }
                catch
                {
                    labelTipoControlE.Text = "false";
                }

                #region REFRESCAMOS BOMBAS ESTOMAGO                
                refreshButton(buttonBombaCultivo, control.BombaCultivo.Estado);
                refreshButton(buttonBombaHCl, control.BombaHClEstomago.Estado);
                refreshButton(buttonPepsina, control.BombaPepsina.Estado);
                if (control.Bomba_Electrolitos.Estado || control.Bomba_Lipasa.Estado)
                    refreshButton(buttonLipasa, true);
                else
                    refreshButton(buttonLipasa, false);
                refreshButton(buttonTrasvaseE_I, control.BombaTrasvaseE_I.Estado);
                #endregion

                #endregion

                #region REFRESCAMOS INDICADORES INTESTINO

                labelPHI.Text = control.PHmetroIntestino.PH.ToString("0.00");
                labelPHIref.Text = control.PHI.ToString();

                labelVaciadoI_V.Text = control.Bomba_Vaciado_Intestino.voltaje.ToString("0.00");
                labelVaciadoI_RPM.Text = control.Bomba_Vaciado_Intestino.rpm.ToString("0.00");
                labelVaciadoI_Q.Text = control.Bomba_Vaciado_Intestino.caudal.ToString("0.00");

                try
                {
                    labelControlActivoI.Text = control.MiControlPHIntestino.ControlActivo.ToString();
                }
                catch
                {
                    labelControlActivoI.Text = "false";
                }

                try
                {
                    if (control.MiControlPHIntestino.ControlAcido)
                        labelTipoControlI.Text = "ÁCIDO";
                    else
                        labelTipoControlI.Text = "BÁSICO";
                }
                catch
                {
                    labelTipoControlI.Text = "false";
                }

                #region REFRESCAMOS BOMBAS INTESTINO
                refreshButton(buttonBiliar2, control.Bomba_Extracto_Biliar2.Estado);
                refreshButton(buttonBiliar4, control.Bomba_Extracto_Biliar4.Estado);
                refreshButton(buttonPancreatina, control.BombaPancreatinaIntestino.Estado);
                refreshButton(buttonNaOH, control.BombaNaOHIntestino.Estado);
                refreshButton(buttonBombaIntestino, control.BombaEntrada.Estado);
                refreshButton(buttonBombaEntrada, control.BombaEntrada.Estado);
                #endregion
                #endregion

                #region REFRESCAMOS GRÁFICAS DIGESTOR SUPLENTE

                GraficaPHE.AddPoint(Convert.ToDouble(control.MuestrasRefresco), control.PHmetroEstomago.PH);
                GraficaPHI.AddPoint(Convert.ToDouble(control.MuestrasRefresco), control.PHmetroIntestino.PH);

                #endregion

            }));
        }

        public void REFRESH_GUI_COLON()                 //Refresca indicadores del Colon
        {
            this.BeginInvoke((MethodInvoker)(() =>
            {

                #region REFRESCAMOS BOMBAS

                refreshButton(buttonBombaIntestino, control.BombaEntrada.Estado);
                refreshButton(buttonBombaEntrada, control.BombaEntrada.Estado);
                refreshButton(buttonBombaPH0, control.BombaPH0.Estado);
                refreshButton(buttonBombaPH1, control.BombaPH1.Estado);
                refreshButton(buttonBombaPH2, control.BombaPH2.Estado);
                refreshButton(buttonBomba0_1, control.Bomba0_1.Estado);
                refreshButton(buttonBomba1_2, control.Bomba1_2.Estado);
                refreshButton(buttonBombaSalida, control.BombaSalida.Estado);

                #endregion

                #region REFRESCAMOS SENSORES DE NIVEL

                refreshButton(buttonNivel0, control.SensorNivel0.Estado);
                refreshButton(buttonNivel1, control.SensorNivel1.Estado);
                refreshButton(buttonNivel2, control.SensorNivel2.Estado);

                #endregion

                #region GRAFICAMOS LOS PHS

                GraficaPH0.AddPoint(Convert.ToDouble(control.MuestrasRefresco), control.PHmetro0.PH);
                GraficaPH1.AddPoint(Convert.ToDouble(control.MuestrasRefresco), control.PHmetro1.PH);
                GraficaPH2.AddPoint(Convert.ToDouble(control.MuestrasRefresco), control.PHmetro2.PH);

                #endregion

                #region REFRESCAMOS INDICADORES PH
                labelPH0.Text = control.PHmetro0.PH.ToString("0.00");
                labelPH1.Text = control.PHmetro1.PH.ToString("0.00");
                labelPH2.Text = control.PHmetro2.PH.ToString("0.00");

                labelPH0ref.Text = control.PHC0.ToString();
                labelPH1ref.Text = control.PHC1.ToString();
                labelPH2ref.Text = control.PHC2.ToString();

                try
                {
                    labelControlActivo0.Text = control.MiControlPH0.ControlActivo.ToString();
                }
                catch
                {
                    labelControlActivo0.Text = "false";
                }

                try
                {
                    labelControlActivo1.Text = control.MiControlPH1.ControlActivo.ToString();
                }
                catch
                {
                    labelControlActivo1.Text = "false";
                }

                try
                {
                    labelControlActivo2.Text = control.MiControlPH2.ControlActivo.ToString();
                }
                catch
                {
                    labelControlActivo2.Text = "false";
                }

                try
                {
                    if (control.MiControlPH0.ControlAcido)
                        labelTipoControl0.Text = "ÁCIDO";
                    else
                        labelTipoControl0.Text = "BÁSICO";
                }
                catch
                {
                    labelTipoControl0.Text = "false";
                }

                try
                {
                    if (control.MiControlPH1.ControlAcido)
                        labelTipoControl1.Text = "ÁCIDO";
                    else
                        labelTipoControl1.Text = "BÁSICO";
                }
                catch
                {
                    labelTipoControl1.Text = "false";
                }

                try
                {
                    if (control.MiControlPH2.ControlAcido)
                        labelTipoControl2.Text = "ÁCIDO";
                    else
                        labelTipoControl2.Text = "BÁSICO";
                }
                catch
                {
                    labelTipoControl2.Text = "false";
                }
                #endregion

            }));

        }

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

        #endregion

        #region EVENTOS frmDigestoryColon

        private void frmDigestoryColonNew_Load(object sender, EventArgs e)
        {

            #region ONLOAD COLON
            //buttonSTART.Enabled = true;
            //buttonSTOP.Enabled = true;
            
            #endregion

        }

        private void frmDigestoryColonNew_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.control.CLOSE_APPLICATION();
        }

        #region BUTTONS GENERAL

        private void buttonSTART_Click(object sender, EventArgs e)
        {
            control.buttonSTART_Click();
        }

        private void buttonSTOP_Click(object sender, EventArgs e)
        {
            control.buttonSTOP_Click();
        }
        
        private void pictureBoxSTARTSTOP_Click(object sender, EventArgs e)
        {
            if(control.Start_Colon)
            {
                control.buttonSTOP_Click();
                pictureBoxSTARTSTOP.Image = Properties.Resources.icons8_toggle_off_240;
            }
            else
            {
                control.buttonSTART_Click();
                pictureBoxSTARTSTOP.Image = Properties.Resources.icons8_toggle_on_240;

                CLEAR_GRAPHS();
            }
        }

        private void buttonBloqueoC_Click(object sender, EventArgs e)
        {        
            //if (buttonBloqueoC.Text == "PANTALLA DESBLOQUEADA")
            //    buttonBloqueoC.Text = "PANTALLA BLOQUEADA";
            //else
            //    buttonBloqueoC.Text = "PANTALLA DESBLOQUEADA";
            bloquearInterface();
        }        

        private void pictureBoxBloqueo_Click(object sender, EventArgs e)
        {
            bloqueo = !bloqueo;
            if (bloqueo)
                pictureBoxBloqueo.Image = Properties.Resources.icons8_lock_240;
            else
                pictureBoxBloqueo.Image = Properties.Resources.icons8_padlock_240;
            bloquearInterface();
        }

        public void bloquearInterface()
        {
            tabControl.Enabled = !bloqueo;
            //buttonSTART.Enabled = !bloqueo;
            //buttonSTOP.Enabled = !bloqueo;
            pictureBoxSTARTSTOP.Enabled = !bloqueo;
            //buttonMODO.Enabled = !bloqueo;
            pictureBoxMODO.Enabled = !bloqueo;
            //buttonConfigurar.Enabled = !bloqueo;
            pictureBoxConfigurar.Enabled = !bloqueo;
        }

        private void buttonMODO_Click(object sender, EventArgs e)
        {
            control.buttonMODO_Click();
        }
        
        private void pictureBoxMODO_Click(object sender, EventArgs e)
        {
            control.buttonMODO_Click();
        }

        private void buttonNiñoAdulto_Click(object sender, EventArgs e)
        {
            control.buttonNiñoAdulto_Click();
        }

        private void buttonConfigurar_Click(object sender, EventArgs e)
        {
            control.buttonConfigurar_Click();
        }
        
        private void pictureBoxConfigurar_Click(object sender, EventArgs e)
        {
            control.buttonConfigurar_Click();
        }

        #endregion

        #region BUTTONS DIGESTOR


        private void buttonBombaCultivo_Click(object sender, EventArgs e)
        {
            control.buttonBombaCultivo_Click();
        }

        private void buttonBombaHCl_Click(object sender, EventArgs e)
        {
            control.buttonBombaHCl_Click();
        }

        private void buttonPepsina_Click(object sender, EventArgs e)
        {
            control.buttonPepsina_Click();
        }

        private void buttonLipasa_Click(object sender, EventArgs e)
        {
            control.buttonLipasa_Click();
        }


        private void buttonTrasvaseE_I_Click(object sender, EventArgs e)
        {
            control.buttonTrasvaseE_I_Click();
        }

        private void buttonBiliar4_Click(object sender, EventArgs e)
        {
            control.buttonBiliar4_Click();
        }

        private void buttonBiliar2_Click(object sender, EventArgs e)
        {
            control.buttonBiliar2_Click();
        }

        private void buttonPancreatina_Click(object sender, EventArgs e)
        {
            control.buttonPancreatina_Click();
        }

        private void buttonNaOH_Click(object sender, EventArgs e)
        {
            control.buttonNaOH_Click();
        }


        private void labelTipoControlE_Click(object sender, EventArgs e)
        {
            control.labelTipoControlE_Click();
        }

        private void labelTipoControlI_Click(object sender, EventArgs e)
        {
            control.labelTipoControlI_Click();
        }

        private void buttonBombaIntestino_Click(object sender, EventArgs e)
        {
            control.buttonBombaEntrada_Click();
        }
        #endregion

        #region BUTTONS COLON

        private void buttonBombaEntrada_Click(object sender, EventArgs e)
        {
            control.buttonBombaEntrada_Click();
        }

        private void buttonBombaPH0_Click(object sender, EventArgs e)
        {
            control.buttonBombaPH0_Click();
        }

        private void buttonBomba0_1_Click(object sender, EventArgs e)
        {
            control.buttonBomba0_1_Click();
        }

        private void buttonBombaPH1_Click(object sender, EventArgs e)
        {
            control.buttonBombaPH1_Click();
        }

        private void buttonBomba1_2_Click(object sender, EventArgs e)
        {
            control.buttonBomba1_2_Click();
        }

        private void buttonBombaPH2_Click(object sender, EventArgs e)
        {
            control.buttonBombaPH2_Click();
        }

        private void buttonBombaSalida_Click(object sender, EventArgs e)
        {
            control.buttonBombaSalida_Click();
        }

        private void buttonNivel0_Click(object sender, EventArgs e)
        {
        }

        private void buttonNivel1_Click(object sender, EventArgs e)
        {
        }

        private void buttonNivel2_Click(object sender, EventArgs e)
        {
        }

        private void labelTipoControl0_Click(object sender, EventArgs e)
        {
            control.labelTipoControl0_Click();
        }

        private void labelTipoControl1_Click(object sender, EventArgs e)
        {
            control.labelTipoControl1_Click();
        }

        private void labelTipoControl2_Click(object sender, EventArgs e)
        {
            control.labelTipoControl2_Click();
        }


        #endregion

        #endregion

    }
}
