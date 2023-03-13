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

    public partial class frmTestBombaVaciado : Form
    {

        public BombaVaciado MiBombaVaciado;
        public NIDO BombaTension;

        public frmTestBombaVaciado(BombaVaciado MiBombaVaciado_, NIDO BombaTension_)
        {
            InitializeComponent();

            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            MiBombaVaciado = MiBombaVaciado_;
            BombaTension = BombaTension_;

            this.labelNombre.Text = MiBombaVaciado.Nombre;
            this.labelmrpm.Text = MiBombaVaciado.mrpm.ToString();
            this.labelnrpm.Text = MiBombaVaciado.nrpm.ToString();
            this.labelmcaudal.Text = MiBombaVaciado.mcaudal.ToString();
            this.labelncaudal.Text = MiBombaVaciado.ncaudal.ToString();
        }

        private void frmTestBombaVaciado_Load(object sender, EventArgs e)
        {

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
