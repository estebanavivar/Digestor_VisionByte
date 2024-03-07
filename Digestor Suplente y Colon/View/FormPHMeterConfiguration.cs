using System;
using System.Windows.Forms;

namespace Digestor_Suplente_y_Colon
{
    public partial class FormPHMeterConfiguration : Form
    {
        public string SN { get; set; }

        public FormPHMeterConfiguration(string pHMeterName, string sn)
        {

            InitializeComponent();

            SN = sn.ToString();

            // Delete arrows from numeric updown
            SNnumericUpDown.Controls[0].Hide();
            SNnumericUpDown.Controls[1].Width -= 4;

            SNnumericUpDown.Value = Convert.ToInt32(sn);
            labelNombre.Text = pHMeterName;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void acceptButton_Click(object sender, EventArgs e)
        {
            SN = SNnumericUpDown.Value.ToString();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void SNnumericUpDown_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                acceptButton_Click(sender, new EventArgs());
            }
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        private void FormPHMeterConfiguration_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                acceptButton_Click(sender, new EventArgs());
            }
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
