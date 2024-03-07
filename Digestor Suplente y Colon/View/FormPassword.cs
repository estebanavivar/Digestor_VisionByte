using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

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
            byte[] ciphertext = Convert.FromBase64String(Properties.Settings.Default.password);
            byte[] entropy = Convert.FromBase64String(Properties.Settings.Default.entropy);

            byte[] plaintext = ProtectedData.Unprotect(ciphertext, entropy, DataProtectionScope.CurrentUser);

            string pass = Encoding.UTF8.GetString(plaintext);

            if (pass.Equals(inputPassword))
            {
                return true;
            }

            return false;
        }

        private void changePasswordLabel_Click(object sender, EventArgs e)
        {
            FormChangePassword formChangePassword = new FormChangePassword();
            formChangePassword.ShowDialog();
        }
    }
}
