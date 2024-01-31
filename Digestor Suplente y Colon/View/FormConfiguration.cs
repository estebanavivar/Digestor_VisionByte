using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digestor_Suplente_y_Colon.View
{
    public partial class frmConfiguration : Form
    {
        public frmConfiguration()
        {
            InitializeComponent();
        }

        private void changePasswordButton_Click(object sender, EventArgs e)
        {
            FormChangePassword frmChangePassword = new FormChangePassword();
            frmChangePassword.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormPHMeterConfiguration frmPHMeter = new FormPHMeterConfiguration();
            frmPHMeter.ShowDialog();
        }
    }
}
