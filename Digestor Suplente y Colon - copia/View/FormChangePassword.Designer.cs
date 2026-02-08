namespace Digestor_Suplente_y_Colon
{
    partial class FormChangePassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormChangePassword));
            this.oldPasswordLabel = new System.Windows.Forms.Label();
            this.newPasswordLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.previousPasswordTextBox = new System.Windows.Forms.TextBox();
            this.newPasswordTextBox = new System.Windows.Forms.TextBox();
            this.repeatPasswordTextBox = new System.Windows.Forms.TextBox();
            this.previousPictureBox = new System.Windows.Forms.PictureBox();
            this.newPictureBox = new System.Windows.Forms.PictureBox();
            this.repeatPictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.previousPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.newPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repeatPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // oldPasswordLabel
            // 
            this.oldPasswordLabel.AutoSize = true;
            this.oldPasswordLabel.Location = new System.Drawing.Point(41, 45);
            this.oldPasswordLabel.Name = "oldPasswordLabel";
            this.oldPasswordLabel.Size = new System.Drawing.Size(99, 13);
            this.oldPasswordLabel.TabIndex = 0;
            this.oldPasswordLabel.Text = "Contraseña anterior";
            // 
            // newPasswordLabel
            // 
            this.newPasswordLabel.AutoSize = true;
            this.newPasswordLabel.Location = new System.Drawing.Point(41, 74);
            this.newPasswordLabel.Name = "newPasswordLabel";
            this.newPasswordLabel.Size = new System.Drawing.Size(94, 13);
            this.newPasswordLabel.TabIndex = 1;
            this.newPasswordLabel.Text = "Contraseña nueva";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(46, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 13);
            this.label3.TabIndex = 2;
            // 
            // previousPasswordTextBox
            // 
            this.previousPasswordTextBox.Location = new System.Drawing.Point(164, 42);
            this.previousPasswordTextBox.Name = "previousPasswordTextBox";
            this.previousPasswordTextBox.Size = new System.Drawing.Size(100, 20);
            this.previousPasswordTextBox.TabIndex = 3;
            this.previousPasswordTextBox.UseSystemPasswordChar = true;
            this.previousPasswordTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.previousPasswordTextBox_KeyDown);
            // 
            // newPasswordTextBox
            // 
            this.newPasswordTextBox.Location = new System.Drawing.Point(164, 71);
            this.newPasswordTextBox.Name = "newPasswordTextBox";
            this.newPasswordTextBox.Size = new System.Drawing.Size(100, 20);
            this.newPasswordTextBox.TabIndex = 4;
            this.newPasswordTextBox.UseSystemPasswordChar = true;
            this.newPasswordTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.newPasswordTextBox_KeyDown);
            // 
            // repeatPasswordTextBox
            // 
            this.repeatPasswordTextBox.Location = new System.Drawing.Point(164, 98);
            this.repeatPasswordTextBox.Name = "repeatPasswordTextBox";
            this.repeatPasswordTextBox.Size = new System.Drawing.Size(100, 20);
            this.repeatPasswordTextBox.TabIndex = 5;
            this.repeatPasswordTextBox.UseSystemPasswordChar = true;
            this.repeatPasswordTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.repeatPasswordTextBox_KeyDown);
            // 
            // previousPictureBox
            // 
            this.previousPictureBox.Image = global::Digestor_Suplente_y_Colon.Properties.Resources.icons8_closed_eye_240;
            this.previousPictureBox.InitialImage = null;
            this.previousPictureBox.Location = new System.Drawing.Point(270, 42);
            this.previousPictureBox.Name = "previousPictureBox";
            this.previousPictureBox.Size = new System.Drawing.Size(20, 20);
            this.previousPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.previousPictureBox.TabIndex = 6;
            this.previousPictureBox.TabStop = false;
            this.previousPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.previousPictureBox_MouseDown);
            this.previousPictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.previousPictureBox_MouseUp);
            // 
            // newPictureBox
            // 
            this.newPictureBox.Image = global::Digestor_Suplente_y_Colon.Properties.Resources.icons8_closed_eye_240;
            this.newPictureBox.InitialImage = null;
            this.newPictureBox.Location = new System.Drawing.Point(270, 71);
            this.newPictureBox.Name = "newPictureBox";
            this.newPictureBox.Size = new System.Drawing.Size(20, 20);
            this.newPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.newPictureBox.TabIndex = 7;
            this.newPictureBox.TabStop = false;
            this.newPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.newPictureBox_MouseDown);
            this.newPictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.newPictureBox_MouseUp);
            // 
            // repeatPictureBox
            // 
            this.repeatPictureBox.Image = global::Digestor_Suplente_y_Colon.Properties.Resources.icons8_closed_eye_240;
            this.repeatPictureBox.InitialImage = null;
            this.repeatPictureBox.Location = new System.Drawing.Point(270, 98);
            this.repeatPictureBox.Name = "repeatPictureBox";
            this.repeatPictureBox.Size = new System.Drawing.Size(20, 20);
            this.repeatPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.repeatPictureBox.TabIndex = 8;
            this.repeatPictureBox.TabStop = false;
            this.repeatPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.repeatPictureBox_MouseDown);
            this.repeatPictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.repeatPictureBox_MouseUp);
            // 
            // FormChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CausesValidation = false;
            this.ClientSize = new System.Drawing.Size(320, 154);
            this.Controls.Add(this.repeatPictureBox);
            this.Controls.Add(this.newPictureBox);
            this.Controls.Add(this.previousPictureBox);
            this.Controls.Add(this.repeatPasswordTextBox);
            this.Controls.Add(this.newPasswordTextBox);
            this.Controls.Add(this.previousPasswordTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.newPasswordLabel);
            this.Controls.Add(this.oldPasswordLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormChangePassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cambiar contraseña";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.previousPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.newPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repeatPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label oldPasswordLabel;
        private System.Windows.Forms.Label newPasswordLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox previousPasswordTextBox;
        private System.Windows.Forms.TextBox newPasswordTextBox;
        private System.Windows.Forms.TextBox repeatPasswordTextBox;
        private System.Windows.Forms.PictureBox previousPictureBox;
        private System.Windows.Forms.PictureBox newPictureBox;
        private System.Windows.Forms.PictureBox repeatPictureBox;
    }
}