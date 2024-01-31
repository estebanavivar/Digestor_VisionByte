namespace Digestor_Suplente_y_Colon.View
{
    partial class frmConfiguration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConfiguration));
            this.generalConfigGroupBox = new System.Windows.Forms.GroupBox();
            this.changePasswordButton = new System.Windows.Forms.Button();
            this.upperGroupBox = new System.Windows.Forms.GroupBox();
            this.devicesGroupBox = new System.Windows.Forms.GroupBox();
            this.configPHMeterButton = new System.Windows.Forms.Button();
            this.generalConfigGroupBox.SuspendLayout();
            this.upperGroupBox.SuspendLayout();
            this.devicesGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // generalConfigGroupBox
            // 
            this.generalConfigGroupBox.Controls.Add(this.changePasswordButton);
            this.generalConfigGroupBox.Location = new System.Drawing.Point(13, 21);
            this.generalConfigGroupBox.Name = "generalConfigGroupBox";
            this.generalConfigGroupBox.Size = new System.Drawing.Size(425, 110);
            this.generalConfigGroupBox.TabIndex = 0;
            this.generalConfigGroupBox.TabStop = false;
            this.generalConfigGroupBox.Text = "General";
            // 
            // changePasswordButton
            // 
            this.changePasswordButton.BackColor = System.Drawing.SystemColors.Control;
            this.changePasswordButton.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.changePasswordButton.Location = new System.Drawing.Point(6, 19);
            this.changePasswordButton.Name = "changePasswordButton";
            this.changePasswordButton.Size = new System.Drawing.Size(110, 30);
            this.changePasswordButton.TabIndex = 0;
            this.changePasswordButton.Text = "Cambiar contraseña";
            this.changePasswordButton.UseVisualStyleBackColor = false;
            this.changePasswordButton.Click += new System.EventHandler(this.changePasswordButton_Click);
            // 
            // upperGroupBox
            // 
            this.upperGroupBox.Controls.Add(this.devicesGroupBox);
            this.upperGroupBox.ForeColor = System.Drawing.SystemColors.ControlText;
            this.upperGroupBox.Location = new System.Drawing.Point(6, 12);
            this.upperGroupBox.Name = "upperGroupBox";
            this.upperGroupBox.Size = new System.Drawing.Size(438, 277);
            this.upperGroupBox.TabIndex = 1;
            this.upperGroupBox.TabStop = false;
            // 
            // devicesGroupBox
            // 
            this.devicesGroupBox.Controls.Add(this.configPHMeterButton);
            this.devicesGroupBox.Location = new System.Drawing.Point(7, 125);
            this.devicesGroupBox.Name = "devicesGroupBox";
            this.devicesGroupBox.Size = new System.Drawing.Size(425, 145);
            this.devicesGroupBox.TabIndex = 0;
            this.devicesGroupBox.TabStop = false;
            this.devicesGroupBox.Text = "Dispositivos";
            // 
            // configPHMeterButton
            // 
            this.configPHMeterButton.Location = new System.Drawing.Point(7, 20);
            this.configPHMeterButton.Name = "configPHMeterButton";
            this.configPHMeterButton.Size = new System.Drawing.Size(110, 30);
            this.configPHMeterButton.TabIndex = 0;
            this.configPHMeterButton.Text = "PHMetros";
            this.configPHMeterButton.UseVisualStyleBackColor = true;
            this.configPHMeterButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmConfiguration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(456, 295);
            this.Controls.Add(this.generalConfigGroupBox);
            this.Controls.Add(this.upperGroupBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConfiguration";
            this.Text = "Configuración";
            this.TopMost = true;
            this.generalConfigGroupBox.ResumeLayout(false);
            this.upperGroupBox.ResumeLayout(false);
            this.devicesGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox generalConfigGroupBox;
        private System.Windows.Forms.GroupBox upperGroupBox;
        private System.Windows.Forms.Button changePasswordButton;
        private System.Windows.Forms.GroupBox devicesGroupBox;
        private System.Windows.Forms.Button configPHMeterButton;
    }
}