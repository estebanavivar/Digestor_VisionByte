using System;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace Digestor_Suplente_y_Colon
{
    public partial class FormChangePassword : Form
    {
        public FormChangePassword()
        {
            InitializeComponent();
        }

        private void previousPasswordTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                storePassword(previousPasswordTextBox.Text, newPasswordTextBox.Text, repeatPasswordTextBox.Text);
            }
        }

        private void newPasswordTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                storePassword(previousPasswordTextBox.Text, newPasswordTextBox.Text, repeatPasswordTextBox.Text);
            }
        }

        private void repeatPasswordTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                storePassword(previousPasswordTextBox.Text, newPasswordTextBox.Text, repeatPasswordTextBox.Text);
            }
        }

        private void storePassword(string oldPassword, string newPassword, string repeatPassword)
        {
            byte[] oldciphertext = Convert.FromBase64String(Properties.Settings.Default.password);
            byte[] oldentropy = Convert.FromBase64String(Properties.Settings.Default.entropy);

            string oldPasswordStored = Encoding.UTF8.GetString(ProtectedData.Unprotect(oldciphertext, oldentropy, DataProtectionScope.CurrentUser));

            if (!oldPasswordStored.Equals(oldPassword))
            {
                MessageBox.Show("Contraseña anterior incorrecta", "Error");
                return;
            }

            if (!newPassword.Equals(repeatPassword))
            {
                MessageBox.Show("Las contraseñas no coinciden", "Error");
                return;
            }

            byte[] plaintext = Encoding.UTF8.GetBytes(newPassword);

            byte[] entropy = new byte[20];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(entropy);
            }
            byte[] ciphertext = ProtectedData.Protect(plaintext, entropy, DataProtectionScope.CurrentUser);
            Properties.Settings.Default.password = Convert.ToBase64String(ciphertext);
            Properties.Settings.Default.entropy = Convert.ToBase64String(entropy);

            Properties.Settings.Default.Save();

            DialogResult = DialogResult.OK;
        }

        private void previousPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowPassword(previousPasswordTextBox, previousPictureBox);
            }
        }

        private void previousPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                HidePassword(previousPasswordTextBox, previousPictureBox);
            }
        }

        private void newPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowPassword(newPasswordTextBox, newPictureBox);
            }
        }

        private void newPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                HidePassword(newPasswordTextBox, newPictureBox);
            }
        }

        private void repeatPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowPassword(repeatPasswordTextBox, repeatPictureBox);
            }
        }

        private void repeatPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                HidePassword(repeatPasswordTextBox, repeatPictureBox);
            }
        }

        private void ShowPassword(TextBox textBox, PictureBox pictureBox)
        {
            textBox.UseSystemPasswordChar = false;
            pictureBox.Image = Properties.Resources.icons8_eye_240;
        }

        private void HidePassword(TextBox textBox, PictureBox pictureBox)
        {
            textBox.UseSystemPasswordChar = true;
            pictureBox.Image = Properties.Resources.icons8_closed_eye_240;
        }
    }
}
