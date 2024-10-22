using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using BCrypt.Net;

namespace Digestor_Suplente_y_Colon
{
    public partial class FormPassword : Form
    {
        public bool FormValidation = false;

        public FormPassword()
        {
            InitializeComponent();
        }

        private void passwordTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (passwordCheck(passwordTextBox.Text))
                {
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta");
                }
            }
        }

        private bool passwordCheck(string inputPassword)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(inputPassword);

            string pass = Properties.Settings.Default.password;

            if (BCrypt.Net.BCrypt.Verify(inputPassword, pass))
                return true;

            return false;
        }

        private void changePasswordLabel_Click(object sender, EventArgs e)
        {
            FormChangePassword formChangePassword = new FormChangePassword();
            formChangePassword.ShowDialog();
        }
    }
}
