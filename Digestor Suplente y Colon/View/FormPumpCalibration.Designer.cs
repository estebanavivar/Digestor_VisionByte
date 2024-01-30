namespace Digestor_Suplente_y_Colon
{
    partial class FormPumpCalibration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPumpCalibration));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.NumericUpDownNCaudal = new System.Windows.Forms.NumericUpDown();
            this.NumericUpDownMCaudal = new System.Windows.Forms.NumericUpDown();
            this.NumericUpDownMRPM = new System.Windows.Forms.NumericUpDown();
            this.NumericUpDownNRPM = new System.Windows.Forms.NumericUpDown();
            this.labelNombre = new System.Windows.Forms.Label();
            this.buttonCancelPumpConfiguration = new System.Windows.Forms.Button();
            this.buttonSavePumpConfiguration = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownNCaudal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownMCaudal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownMRPM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownNRPM)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label4, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.label5, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.NumericUpDownNCaudal, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.NumericUpDownMCaudal, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.NumericUpDownMRPM, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.NumericUpDownNRPM, 3, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 70);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(457, 108);
            this.tableLayoutPanel1.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(3, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 54);
            this.label3.TabIndex = 19;
            this.label3.Text = "mcaudal";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(231, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 54);
            this.label4.TabIndex = 20;
            this.label4.Text = "mrpm";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label5.Location = new System.Drawing.Point(231, 54);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 54);
            this.label5.TabIndex = 21;
            this.label5.Text = "nrpm";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(3, 54);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 54);
            this.label6.TabIndex = 22;
            this.label6.Text = "ncaudal";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // NumericUpDownNCaudal
            // 
            this.NumericUpDownNCaudal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.NumericUpDownNCaudal.DecimalPlaces = 4;
            this.NumericUpDownNCaudal.Increment = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.NumericUpDownNCaudal.Location = new System.Drawing.Point(140, 71);
            this.NumericUpDownNCaudal.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.NumericUpDownNCaudal.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.NumericUpDownNCaudal.Name = "NumericUpDownNCaudal";
            this.NumericUpDownNCaudal.Size = new System.Drawing.Size(85, 20);
            this.NumericUpDownNCaudal.TabIndex = 25;
            // 
            // NumericUpDownMCaudal
            // 
            this.NumericUpDownMCaudal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.NumericUpDownMCaudal.DecimalPlaces = 4;
            this.NumericUpDownMCaudal.Increment = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.NumericUpDownMCaudal.Location = new System.Drawing.Point(140, 17);
            this.NumericUpDownMCaudal.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.NumericUpDownMCaudal.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.NumericUpDownMCaudal.Name = "NumericUpDownMCaudal";
            this.NumericUpDownMCaudal.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.NumericUpDownMCaudal.Size = new System.Drawing.Size(85, 20);
            this.NumericUpDownMCaudal.TabIndex = 23;
            // 
            // NumericUpDownMRPM
            // 
            this.NumericUpDownMRPM.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.NumericUpDownMRPM.DecimalPlaces = 4;
            this.NumericUpDownMRPM.Increment = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.NumericUpDownMRPM.Location = new System.Drawing.Point(368, 17);
            this.NumericUpDownMRPM.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.NumericUpDownMRPM.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.NumericUpDownMRPM.Name = "NumericUpDownMRPM";
            this.NumericUpDownMRPM.Size = new System.Drawing.Size(86, 20);
            this.NumericUpDownMRPM.TabIndex = 26;
            // 
            // NumericUpDownNRPM
            // 
            this.NumericUpDownNRPM.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.NumericUpDownNRPM.DecimalPlaces = 4;
            this.NumericUpDownNRPM.Increment = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.NumericUpDownNRPM.Location = new System.Drawing.Point(368, 71);
            this.NumericUpDownNRPM.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.NumericUpDownNRPM.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.NumericUpDownNRPM.Name = "NumericUpDownNRPM";
            this.NumericUpDownNRPM.Size = new System.Drawing.Size(86, 20);
            this.NumericUpDownNRPM.TabIndex = 27;
            // 
            // labelNombre
            // 
            this.labelNombre.AutoSize = true;
            this.labelNombre.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.labelNombre.Location = new System.Drawing.Point(166, 30);
            this.labelNombre.Name = "labelNombre";
            this.labelNombre.Size = new System.Drawing.Size(106, 13);
            this.labelNombre.TabIndex = 19;
            this.labelNombre.Text = "Nombre Bomba";
            // 
            // buttonCancelPumpConfiguration
            // 
            this.buttonCancelPumpConfiguration.Location = new System.Drawing.Point(291, 203);
            this.buttonCancelPumpConfiguration.Name = "buttonCancelPumpConfiguration";
            this.buttonCancelPumpConfiguration.Size = new System.Drawing.Size(120, 62);
            this.buttonCancelPumpConfiguration.TabIndex = 22;
            this.buttonCancelPumpConfiguration.Text = "Cancelar";
            this.buttonCancelPumpConfiguration.UseVisualStyleBackColor = true;
            this.buttonCancelPumpConfiguration.Click += new System.EventHandler(this.buttonCancelPumpConfiguration_Click);
            // 
            // buttonSavePumpConfiguration
            // 
            this.buttonSavePumpConfiguration.Location = new System.Drawing.Point(37, 203);
            this.buttonSavePumpConfiguration.Name = "buttonSavePumpConfiguration";
            this.buttonSavePumpConfiguration.Size = new System.Drawing.Size(120, 62);
            this.buttonSavePumpConfiguration.TabIndex = 21;
            this.buttonSavePumpConfiguration.Text = "Guardar";
            this.buttonSavePumpConfiguration.UseVisualStyleBackColor = true;
            this.buttonSavePumpConfiguration.Click += new System.EventHandler(this.buttonSavePumpConfiguration_Click);
            // 
            // FormPumpCalibration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(481, 277);
            this.Controls.Add(this.buttonCancelPumpConfiguration);
            this.Controls.Add(this.buttonSavePumpConfiguration);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.labelNombre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormPumpCalibration";
            this.Text = "Calibración";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownNCaudal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownMCaudal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownMRPM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownNRPM)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelNombre;
        private System.Windows.Forms.Button buttonCancelPumpConfiguration;
        private System.Windows.Forms.Button buttonSavePumpConfiguration;
        private System.Windows.Forms.NumericUpDown NumericUpDownMCaudal;
        private System.Windows.Forms.NumericUpDown NumericUpDownNCaudal;
        private System.Windows.Forms.NumericUpDown NumericUpDownMRPM;
        private System.Windows.Forms.NumericUpDown NumericUpDownNRPM;
    }
}