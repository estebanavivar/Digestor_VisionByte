using System;
using System.Windows.Forms;

namespace Digestor_Suplente_y_Colon
{   
    public partial class frmTestBombaVaciado : Form
    {

        public BombaVaciado MiBombaVaciado;
        public NIDO BombaTension;

        public frmTestBombaVaciado(BombaVaciado MiBombaVaciado_, NIDO BombaTension_)
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;

            MiBombaVaciado = MiBombaVaciado_;
            BombaTension = BombaTension_;

            labelNombre.Text = MiBombaVaciado.Name;
            labelmrpm.Text = MiBombaVaciado.Mrpm.ToString();
            labelnrpm.Text = MiBombaVaciado.Nrpm.ToString();
            labelmcaudal.Text = MiBombaVaciado.Mcaudal.ToString();
            labelncaudal.Text = MiBombaVaciado.Ncaudal.ToString();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            try
            {
                double Voltaje = Convert.ToDouble(textBoxVoltaje.Text);
                MiBombaVaciado.SetVoltage(Voltaje);
                BombaTension.SetDO(true);           
                labelrpm.Text = MiBombaVaciado.GetRpm().ToString();
                labelCaudal.Text = MiBombaVaciado.GetCaudal().ToString();
                MiBombaVaciado.Start();
            }
            catch
            {
                MessageBox.Show("Introduce un valor entre 0 y 10");
            }
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            MiBombaVaciado.Stop();
            BombaTension.SetDO(false);
        }

        private void trackBarV_Scroll(object sender, EventArgs e)
        {
            textBoxVoltaje.Text = trackBarV.Value.ToString();
        }

        private void buttonCalibratePump_Click(object sender, EventArgs e)
        {
            Hide();
            FormPumpCalibration formPumpCalibration = new FormPumpCalibration(MiBombaVaciado, BombaTension);
            formPumpCalibration.ShowDialog();

            labelmrpm.Text = MiBombaVaciado.Mrpm.ToString();
            labelnrpm.Text = MiBombaVaciado.Nrpm.ToString();
            labelmcaudal.Text = MiBombaVaciado.Mcaudal.ToString();
            labelncaudal.Text = MiBombaVaciado.Ncaudal.ToString();

            formPumpCalibration.Dispose();
            Show();
        }
    }
}
