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
    public partial class frmSeleccion : Form
    {
        frmTestDigestorSuplente Digestor;
        frmTestColon Colon;
        frmDigestoryColon DigestoryColon;


        public frmSeleccion()
        {
            InitializeComponent();
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }

        private void buttonDigestor_Click(object sender, EventArgs e)
        {
            Digestor = new frmTestDigestorSuplente();
            Digestor.ShowDialog();
        }

        private void buttonColon_Click(object sender, EventArgs e)
        {
            Colon = new frmTestColon();
            Colon.ShowDialog();
        }

        private void buttonDigestorColon_Click(object sender, EventArgs e)
        {
            DigestoryColon= new frmDigestoryColon();
            DigestoryColon.ShowDialog();
        }

        private void frmSeleccion_Load(object sender, EventArgs e)
        {

        }

        private void frmSeleccion_FormClosed(object sender, FormClosedEventArgs e)
        {
           
        }
    }
}
