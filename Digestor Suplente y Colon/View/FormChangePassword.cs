using System;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using BCrypt;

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
            string oldCrypted = Properties.Settings.Default.password;

            if (!BCrypt.Net.BCrypt.Verify(oldPassword, oldCrypted))
            {
                MessageBox.Show("Contraseña anterior incorrecta", "Error");
                return;
            }

            if (!newPassword.Equals(repeatPassword))
            {
                MessageBox.Show("Las contraseñas no coinciden", "Error");
                return;
            }

            string ciphertext = BCrypt.Net.BCrypt.HashPassword(newPassword);

            Properties.Settings.Default.password = ciphertext;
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
