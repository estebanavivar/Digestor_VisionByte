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

            labelNombre.Text = MiBombaVaciado.Nombre;
            labelmrpm.Text = MiBombaVaciado.mrpm.ToString();
            labelnrpm.Text = MiBombaVaciado.nrpm.ToString();
            labelmcaudal.Text = MiBombaVaciado.mcaudal.ToString();
            labelncaudal.Text = MiBombaVaciado.ncaudal.ToString();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            try
            {
                double Voltaje = Convert.ToDouble(textBoxVoltaje.Text);
                MiBombaVaciado.SetVoltaje(Voltaje);
                BombaTension.SetDO(true);           
                labelrpm.Text = MiBombaVaciado.rpm.ToString();
                labelCaudal.Text = MiBombaVaciado.caudal.ToString();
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
    }
}
