using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Timers;
using System.Windows.Forms;
using Digestor_Suplente_y_Colon.View;

namespace Digestor_Suplente_y_Colon
{
    public partial class frmDigestoryColonNew : Form
    {
        // SE DECLARAN Y ACTUALIZAN EN EL FORM

        //Digestor
        ZedGraphManager GraficaPHE;                          //Gráfica para mostrar el PH del estómago
        ZedGraphManager GraficaPHI;                          //Gráfica para mostrar el PH del intestino
        //Colon
        ZedGraphManager GraficaPH0;                          //Gráfica para mostrar el PH0 Colon Ascendente
        ZedGraphManager GraficaPH1;                          //Gráfica para mostrar el PH1 Colon transversal
        ZedGraphManager GraficaPH2;                          //Gráfica para mostrar el PH2 Colon Descendente

        private readonly string Time = "time";
        private readonly string PH = "PH";
        public bool newTrial = true;

        private int clickCounter = 0;
        private DateTime lastClick = DateTime.Now;

        public frmDigestoryColonNew()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

#if !FULL_INST
            tableLayoutPanel15.ColumnStyles.RemoveAt(11);
            tableLayoutPanel15.ColumnCount--;
            tableLayoutPanel15.ColumnStyles.RemoveAt(8);
            tableLayoutPanel15.ColumnCount--;
            tableLayoutPanel15.ColumnStyles.RemoveAt(9);
            tableLayoutPanel15.ColumnCount--;

            tableLayoutPanel15.Controls.Clear();

            tableLayoutPanel15.Controls.Add(cultivoPictureBox,1,0);
            tableLayoutPanel15.Controls.Add(cultivoLabel, 1, 1);
            tableLayoutPanel15.Controls.Add(HclPictureBox, 3, 0);
            tableLayoutPanel15.Controls.Add(hclLabel, 3, 1);
            tableLayoutPanel15.Controls.Add(pepsinaPictureBox, 5, 0);
            tableLayoutPanel15.Controls.Add(pepsinaLabel, 5, 1);
            tableLayoutPanel15.Controls.Add(trasvasePictureBox, 7, 0);
            tableLayoutPanel15.Controls.Add(trasvaseLabel, 7, 1);


            tableLayoutPanel9.ColumnStyles.RemoveAt(10);
            tableLayoutPanel9.ColumnCount--;
            tableLayoutPanel9.ColumnStyles.RemoveAt(0);
            tableLayoutPanel9.ColumnCount--;
            tableLayoutPanel9.ColumnStyles.RemoveAt(1);
            tableLayoutPanel9.ColumnCount--;
            tableLayoutPanel9.ColumnStyles.RemoveAt(2);
            tableLayoutPanel9.ColumnCount--;
            tableLayoutPanel9.ColumnStyles.RemoveAt(3);
            tableLayoutPanel9.ColumnCount--;
            tableLayoutPanel9.ColumnStyles.RemoveAt(4);
            tableLayoutPanel9.ColumnCount--;
                            
            tableLayoutPanel9.Controls.Clear();
                            
            tableLayoutPanel9.Controls.Add(pancreatinaPictureBox, 0, 0);
            tableLayoutPanel9.Controls.Add(pancreatinaLabel, 0, 1);
            tableLayoutPanel9.Controls.Add(NaOHPictureBox, 2, 0);
            tableLayoutPanel9.Controls.Add(NaOHLabel, 2, 1);
            tableLayoutPanel9.Controls.Add(trasvaseIntestinoPictureBox, 4, 0);
            tableLayoutPanel9.Controls.Add(trasvaseIntestinoLabel, 4, 1);

            tableLayoutPanel2.Hide();
            tableLayoutPanel3.Hide();
#endif

            Config.LoadConfig();
            Control.InitControl(this);

            GraficaPHE = new ZedGraphManager(zedGraphControlPHE, "PHE", Time, PH);
            GraficaPHI = new ZedGraphManager(zedGraphControlPHI, "PHI", Time, PH);
            
            GraficaPH0 = new ZedGraphManager(zedGraphControlPH0, "PHA", Time, PH);
            GraficaPH1 = new ZedGraphManager(zedGraphControlPH1, "PHT", Time, PH);
            GraficaPH2 = new ZedGraphManager(zedGraphControlPH2, "PHD", Time, PH);
        }

        public void RefreshButton(Button button, bool active)
        {
            button.BackColor = active ? Color.Orange : Color.WhiteSmoke;
        }

        public void RefreshPump(PictureBox pictureBox, bool active)
        {
            pictureBox.Image = active ? Properties.Resources.icons8_bomba_100_ON : Properties.Resources.icons8_bomba_100_OFF;
        }

        public void RefreshGuiGeneral()
        {
            BeginInvoke((MethodInvoker)(() =>
            {
                if(Control.Start_Colon)
                    labelProgSelccionado.Text = "Ejecutando: " + Control.recipeTitle;
                else
                    labelProgSelccionado.Text = "Programa: " + Control.recipeTitle;

                labelAcciones.Text = Control.Acciones;
                labelCiclo.Text = Control.NumeroCiclo.ToString();
                labelT.Text = Control.NumeroPeriodo.ToString();
                labelminutes.Text = (Convert.ToDouble(Control.NumeroPeriodo) / 60).ToString("0.00");

                UTCToLocalTime();

                if (Control.Start_Colon)
                {
                    pictureBoxSTARTSTOP.Image = Properties.Resources.icons8_pausa_80;
                }
                else
                {
                    pictureBoxSTARTSTOP.Image = Properties.Resources.icons8_play_80;
                }

                if (Control.FastMode)
                {
                    pictureBoxMODO.Image = Properties.Resources.icons8_running_rabbit_80;
                }
                else
                {
                    pictureBoxMODO.Image = Properties.Resources.icons8_snail_80;
                }
            }));
        }

        public void RefreshDigestorSuplenteGui()     //Refresca indicadores Digestor Suplente
        {
            BeginInvoke((MethodInvoker)(() =>
            {

                labelPHE.Text = Control.PHmetroEstomago.PH.ToString("0.00");
                labelPHEref.Text = Control.PHE.ToString();

                labelVaciadoE_V.Text = Control.Bomba_Vaciado_Estomago.GetVoltage().ToString("0.00");
                labelVaciadoE_RPM.Text = Control.Bomba_Vaciado_Estomago.GetRpm().ToString("0.00");
                labelVaciadoE_Q.Text = Control.Bomba_Vaciado_Estomago.GetCaudal().ToString("0.00");


                try
                {
                    labelControlActivoE.Text = Control.MiControlPHEstomago.ControlActivo ? "Activado" : "Desactivado";
                }
                catch
                {
                    labelControlActivoE.Text = "Error";
                }

                try
                {
                    if (Control.MiControlPHEstomago.ControlAcido)
                        labelTipoControlE.Text = "ÁCIDO";
                    else
                        labelTipoControlE.Text = "BÁSICO";
                }
                catch
                {
                    labelTipoControlE.Text = "false";
                }

                RefreshPump(cultivoPictureBox, Control.BombaCultivo.Status);
                RefreshPump(HclPictureBox, Control.BombaHClEstomago.Status);
                RefreshPump(pepsinaPictureBox, Control.BombaPepsina.Status);
#if FULL_INST
                if (Control.Bomba_Lipasa != null && Control.Bomba_Lipasa.Status)
                    RefreshPump(lipasaPictureBox, true);
                else
                    RefreshPump(lipasaPictureBox, false);
#endif
                RefreshPump(trasvasePictureBox, Control.BombaTrasvaseE_I.Status);


                labelPHI.Text = Control.PHmetroIntestino.PH.ToString("0.00");
                labelPHIref.Text = Control.PHI.ToString();

                labelVaciadoI_V.Text = Control.Bomba_Vaciado_Intestino.GetVoltage().ToString("0.00");
                labelVaciadoI_RPM.Text = Control.Bomba_Vaciado_Intestino.GetRpm().ToString("0.00");
                labelVaciadoI_Q.Text = Control.Bomba_Vaciado_Intestino.GetCaudal().ToString("0.00");


                UpdateActiveControl(labelControlActivoI, Control.MiControlPHIntestino);
                RefreshPHControl(labelTipoControlI, Control.MiControlPHIntestino);

#if FULL_INST
                RefreshPump(biliar2PictureBox, Control.Bomba_Extracto_Biliar2.Status);
                RefreshPump(biliar4PictureBox, Control.Bomba_Extracto_Biliar4.Status);
#endif
                RefreshPump(pancreatinaPictureBox, Control.BombaPancreatinaIntestino.Status);
                RefreshPump(NaOHPictureBox, Control.BombaNaOHIntestino.Status);
                RefreshPump(trasvaseIntestinoPictureBox, Control.BombaEntrada.Status);
                RefreshPump(entradaPictureBox, Control.BombaEntrada.Status);

                GraficaPHE.AddPoint(Convert.ToDouble(Control.MuestrasRefresco), Control.PHmetroEstomago.PH);
                GraficaPHI.AddPoint(Convert.ToDouble(Control.MuestrasRefresco), Control.PHmetroIntestino.PH);
            }));
        }

        public void RefreshColonGui()                 //Refresca indicadores del Colon
        {
            BeginInvoke((MethodInvoker)(() =>
            {
                RefreshPump(trasvaseIntestinoPictureBox, Control.BombaEntrada.Status);
                RefreshPump(entradaPictureBox, Control.BombaEntrada.Status);
                RefreshPump(ph0PictureBox, Control.BombaPH0.Status);
                RefreshPump(ph1PictureBox, Control.BombaPH1.Status);
                RefreshPump(ph2PictureBox, Control.BombaPH2.Status);
                RefreshPump(to1PictureBox, Control.Bomba0_1.Status);
                RefreshPump(to2PictureBox, Control.Bomba1_2.Status);
                RefreshPump(salidaPictureBox, Control.BombaSalida.Status);

                RefreshButton(buttonNivel0, Control.SensorNivel0.Status);
                RefreshButton(buttonNivel1, Control.SensorNivel1.Status);
                RefreshButton(buttonNivel2, Control.SensorNivel2.Status);

                GraficaPH0.AddPoint(Convert.ToDouble(Control.MuestrasRefresco), Control.PHmetro0.PH);
                GraficaPH1.AddPoint(Convert.ToDouble(Control.MuestrasRefresco), Control.PHmetro1.PH);
                GraficaPH2.AddPoint(Convert.ToDouble(Control.MuestrasRefresco), Control.PHmetro2.PH);

                labelPH0.Text = Control.PHmetro0.PH.ToString("0.00");
                labelPH1.Text = Control.PHmetro1.PH.ToString("0.00");
                labelPH2.Text = Control.PHmetro2.PH.ToString("0.00");

                labelPH0ref.Text = Control.PHC0.ToString();
                labelPH1ref.Text = Control.PHC1.ToString();
                labelPH2ref.Text = Control.PHC2.ToString();

                // TODO: Check if this causes malfunction, using and changing labels inside a func.
                UpdateActiveControl(labelControlActivo0, Control.MiControlPH0);
                UpdateActiveControl(labelControlActivo1, Control.MiControlPH1);
                UpdateActiveControl(labelControlActivo2, Control.MiControlPH2);

                RefreshPHControl(labelTipoControl0, Control.MiControlPH0);
                RefreshPHControl(labelTipoControl1, Control.MiControlPH1);
                RefreshPHControl(labelTipoControl2, Control.MiControlPH2);
            }));

        }

        public void ClearGraphs()
        {
            //Digestor
            GraficaPHE.ClearCurve();
            GraficaPHI.ClearCurve();
            //Colon
            GraficaPH0.ClearCurve();
            GraficaPH1.ClearCurve();
            GraficaPH2.ClearCurve();
        }

        private void UTCToLocalTime()
        {
            labelhora.Text = Control.TimeNow.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8);
            labelHoraInicio.Text = Control.timeStart.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8);
            labelInicioCiclo.Text = Control.timeStartCiclo.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8);
            labelNextAccion.Text = Control.timeNextAction.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8);
            labelFinCiclo.Text = Control.timeFinCiclo.ToLocalTime().ToString("HH:mm:ss").Substring(0, 8);
        }

        private void frmDigestoryColonNew_FormClosing(object sender, FormClosingEventArgs e)
        {
            Control.CloseApp();
        }
        
        private void pictureBoxSTARTSTOP_Click(object sender, EventArgs e)
        {
            if(Control.Start_Colon)
            {
                Control.buttonPAUSE_Click();
                pictureBoxSTARTSTOP.Image = Properties.Resources.icons8_pausa_80;
                newTrial = false;
            }
            else
            {
                Control.buttonSTART_Click(newTrial);
                pictureBoxSTARTSTOP.Image = Properties.Resources.icons8_play_80;
                ClearGraphs();
            }
        }    

        private void pictureBoxBloqueo_Click(object sender, EventArgs e)
        {
            FormPassword frmPassword = new FormPassword();
            if (frmPassword.ShowDialog() == DialogResult.OK)
            {
                BlockInterface();
            }
        }

        private void BlockInterface()
        {
            ControlBox = !ControlBox;
            ((System.Windows.Forms.Control)tabControl.TabPages[0]).Enabled =
                !((System.Windows.Forms.Control)tabControl.TabPages[0]).Enabled;
            ((System.Windows.Forms.Control)tabControl.TabPages[1]).Enabled =
                !((System.Windows.Forms.Control)tabControl.TabPages[1]).Enabled;

            pictureBoxSTARTSTOP.Enabled = !pictureBoxSTARTSTOP.Enabled;
            restartPictureBox.Enabled = !restartPictureBox.Enabled;
            pictureBoxMODO.Enabled = !pictureBoxMODO.Enabled;
            pictureBoxConfigurar.Enabled = !pictureBoxConfigurar.Enabled;

            pictureBoxBloqueo.Image = pictureBoxMODO.Enabled ?
                Properties.Resources.icons8_padlock_240 :
                Properties.Resources.icons8_lock_240;
        }

        private void UpdateActiveControl(Label label, PHMeterController controlPH)
        {
            try
            {
                label.Text = controlPH.ControlActivo ? "Activado" : "Desactivado";
            }
            catch
            {
                label.Text = "Error";
            }
        }

        private void RefreshPHControl(Label labelControl, PHMeterController controlPH)
        {
            try
            {
                if (controlPH.ControlAcido)
                    labelControl.Text = "ÁCIDO";
                else
                    labelControl.Text = "BÁSICO";
            }
            catch
            {
                labelControl.Text = "false";
            }
        }
        
        private void pictureBoxMODO_Click(object sender, EventArgs e)
        {
            Control.buttonMODO_Click();
        }
        
        private void pictureBoxConfigurar_Click(object sender, EventArgs e)
        {
            Control.buttonConfigurar_Click();
        }

        private void buttonBombaCultivo_Click(object sender, EventArgs e)
        {
            Control.buttonBombaCultivo_Click();
        }

        private void buttonBombaHCl_Click(object sender, EventArgs e)
        {
            Control.buttonBombaHCl_Click();
        }

        private void buttonPepsina_Click(object sender, EventArgs e)
        {
            Control.buttonPepsina_Click();
        }

        private void buttonLipasa_Click(object sender, EventArgs e)
        {
            Control.buttonLipasa_Click();
        }

        private void buttonTrasvaseE_I_Click(object sender, EventArgs e)
        {
            Control.buttonTrasvaseE_I_Click();
        }

        private void buttonBiliar4_Click(object sender, EventArgs e)
        {
            Control.buttonBiliar4_Click();
        }

        private void buttonBiliar2_Click(object sender, EventArgs e)
        {
            Control.buttonBiliar2_Click();
        }

        private void buttonPancreatina_Click(object sender, EventArgs e)
        {
            Control.buttonPancreatina_Click();
        }

        private void buttonNaOH_Click(object sender, EventArgs e)
        {
            Control.buttonNaOH_Click();
        }


        private void labelTipoControlE_Click(object sender, EventArgs e)
        {
            Control.labelTipoControlE_Click();
        }

        private void labelTipoControlI_Click(object sender, EventArgs e)
        {
            Control.labelTipoControlI_Click();
        }

        private void buttonBombaIntestino_Click(object sender, EventArgs e)
        {
            Control.buttonBombaEntrada_Click();
        }

        private void buttonBombaEntrada_Click(object sender, EventArgs e)
        {
            Control.buttonBombaEntrada_Click();
        }

        private void buttonBombaPH0_Click(object sender, EventArgs e)
        {
            Control.buttonBombaPH0_Click();
        }

        private void buttonBomba0_1_Click(object sender, EventArgs e)
        {
            Control.buttonBomba0_1_Click();
        }

        private void buttonBombaPH1_Click(object sender, EventArgs e)
        {
            Control.buttonBombaPH1_Click();
        }

        private void buttonBomba1_2_Click(object sender, EventArgs e)
        {
            Control.buttonBomba1_2_Click();
        }

        private void buttonBombaPH2_Click(object sender, EventArgs e)
        {
            Control.buttonBombaPH2_Click();
        }

        private void buttonBombaSalida_Click(object sender, EventArgs e)
        {
            Control.buttonBombaSalida_Click();
        }

        private void labelTipoControl0_Click(object sender, EventArgs e)
        {
            Control.labelTipoControl0_Click();
        }

        private void labelTipoControl1_Click(object sender, EventArgs e)
        {
            Control.labelTipoControl1_Click();
        }

        private void labelTipoControl2_Click(object sender, EventArgs e)
        {
            Control.labelTipoControl2_Click();
        }

        private void restartPictureBox_Click(object sender, EventArgs e)
        {
            if (Control.Start_Colon || Control.Pause_Colon)
            {
                if (MessageBox.Show("¿Está seguro de querer parar el proceso completamente?", "Advertencia", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Control.buttonSTOP_Click();
                    pictureBoxSTARTSTOP.Image = Properties.Resources.icons8_play_80;
                }
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {
            FormPHMeterConfiguration formPHMeterConfiguration = new FormPHMeterConfiguration("PH Estómago", Properties.Settings.Default.ControlPHE);
            Control.TimerT2.Elapsed -= new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
            if (formPHMeterConfiguration.ShowDialog() == DialogResult.OK)
            {
                Properties.Settings.Default.ControlPHE = formPHMeterConfiguration.SN;
                Properties.Settings.Default.Save();
                Control.RestartStomachPHMeter();
            }
            Control.TimerT2.Elapsed += new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
        }

        private void label23_Click(object sender, EventArgs e)
        {
            FormPHMeterConfiguration formPHMeterConfiguration = new FormPHMeterConfiguration("PH Intestino", Properties.Settings.Default.ControlPHI);
            Control.TimerT2.Elapsed -= new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
            if (formPHMeterConfiguration.ShowDialog() == DialogResult.OK)
            {
                Properties.Settings.Default.ControlPHI = formPHMeterConfiguration.SN;
                Properties.Settings.Default.Save();
                Control.RestartIntestinePHMeter();
            }
            Control.TimerT2.Elapsed += new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
        }

        private void label31_Click(object sender, EventArgs e)
        {
            FormPHMeterConfiguration formPHMeterConfiguration = new FormPHMeterConfiguration("PH Colon Ascendente", Properties.Settings.Default.ControlPH0);
            Control.TimerT2.Elapsed -= new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
            if (formPHMeterConfiguration.ShowDialog() == DialogResult.OK)
            {
                Properties.Settings.Default.ControlPH0 = formPHMeterConfiguration.SN;
                Properties.Settings.Default.Save();
                Control.RestartPH0PHMeter();
            }
            Control.TimerT2.Elapsed += new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
        }

        private void label26_Click(object sender, EventArgs e)
        {
            FormPHMeterConfiguration formPHMeterConfiguration = new FormPHMeterConfiguration("PH Colon Transversal", Properties.Settings.Default.ControlPH1);
            Control.TimerT2.Elapsed -= new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
            if (formPHMeterConfiguration.ShowDialog() == DialogResult.OK)
            {
                Properties.Settings.Default.ControlPH1 = formPHMeterConfiguration.SN;
                Properties.Settings.Default.Save();
                Control.RestartPH1PHMeter();
            }
            Control.TimerT2.Elapsed += new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
        }

        private void label19_Click(object sender, EventArgs e)
        {
            FormPHMeterConfiguration formPHMeterConfiguration = new FormPHMeterConfiguration("PH Colon Descendente", Properties.Settings.Default.ControlPH2);
            Control.TimerT2.Elapsed -= new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
            if (formPHMeterConfiguration.ShowDialog() == DialogResult.OK)
            {
                Properties.Settings.Default.ControlPH2 = formPHMeterConfiguration.SN;
                Properties.Settings.Default.Save();
                Control.RestartPH2PHMeter();
            }
            Control.TimerT2.Elapsed += new ElapsedEventHandler(Control.OnTimedEvent);// Hook up the Elapsed event for the timer.
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            if ((now - lastClick).TotalMilliseconds < 1000)
            {
                clickCounter++;

                if (clickCounter >= 3)
                {
                    try
                    {
                        string tempLocPdf = Path.Combine(Path.GetTempPath(), "dig_user_manual.pdf");
                        File.WriteAllBytes(tempLocPdf, Properties.Resources.NextPM_User_Guide_v3_6);
                        Process.Start(tempLocPdf);
                    }
                    catch
                    { }
                    clickCounter = 0;
                }
            }
            else
            {
                clickCounter = 0;
            }

            lastClick = now;
        }
    }
}
