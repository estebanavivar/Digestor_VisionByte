namespace Digestor_Suplente_y_Colon
{
    partial class frmTestBombaVaciado
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        //protected override void Dispose(bool disposing)
        //{
        //    if (disposing && (components != null))
        //    {
        //        components.Dispose();
        //    }
        //    base.Dispose(disposing);
        //}

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTestBombaVaciado));
            this.buttonStart = new System.Windows.Forms.Button();
            this.buttonStop = new System.Windows.Forms.Button();
            this.textBoxVoltaje = new System.Windows.Forms.TextBox();
            this.labelNombre = new System.Windows.Forms.Label();
            this.labelCaudal = new System.Windows.Forms.Label();
            this.labelrpm = new System.Windows.Forms.Label();
            this.labelmcaudal = new System.Windows.Forms.Label();
            this.labelncaudal = new System.Windows.Forms.Label();
            this.labelmrpm = new System.Windows.Forms.Label();
            this.labelnrpm = new System.Windows.Forms.Label();
            this.trackBarV = new System.Windows.Forms.TrackBar();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonCalibratePump = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarV)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(12, 140);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(160, 62);
            this.buttonStart.TabIndex = 0;
            this.buttonStart.Text = "START";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // buttonStop
            // 
            this.buttonStop.Location = new System.Drawing.Point(200, 140);
            this.buttonStop.Name = "buttonStop";
            this.buttonStop.Size = new System.Drawing.Size(160, 62);
            this.buttonStop.TabIndex = 1;
            this.buttonStop.Text = "STOP";
            this.buttonStop.UseVisualStyleBackColor = true;
            this.buttonStop.Click += new System.EventHandler(this.buttonStop_Click);
            // 
            // textBoxVoltaje
            // 
            this.textBoxVoltaje.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxVoltaje.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxVoltaje.Location = new System.Drawing.Point(12, 99);
            this.textBoxVoltaje.Name = "textBoxVoltaje";
            this.textBoxVoltaje.Size = new System.Drawing.Size(536, 27);
            this.textBoxVoltaje.TabIndex = 9;
            this.textBoxVoltaje.Text = "0";
            // 
            // labelNombre
            // 
            this.labelNombre.AutoSize = true;
            this.labelNombre.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.labelNombre.Location = new System.Drawing.Point(227, 9);
            this.labelNombre.Name = "labelNombre";
            this.labelNombre.Size = new System.Drawing.Size(106, 13);
            this.labelNombre.TabIndex = 10;
            this.labelNombre.Text = "Nombre Bomba";
            // 
            // labelCaudal
            // 
            this.labelCaudal.AutoSize = true;
            this.labelCaudal.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCaudal.Location = new System.Drawing.Point(137, 39);
            this.labelCaudal.Name = "labelCaudal";
            this.labelCaudal.Size = new System.Drawing.Size(65, 18);
            this.labelCaudal.TabIndex = 11;
            this.labelCaudal.Text = "caudal";
            // 
            // labelrpm
            // 
            this.labelrpm.AutoSize = true;
            this.labelrpm.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelrpm.Location = new System.Drawing.Point(405, 39);
            this.labelrpm.Name = "labelrpm";
            this.labelrpm.Size = new System.Drawing.Size(43, 18);
            this.labelrpm.TabIndex = 12;
            this.labelrpm.Text = "rpm";
            // 
            // labelmcaudal
            // 
            this.labelmcaudal.AutoSize = true;
            this.labelmcaudal.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelmcaudal.Location = new System.Drawing.Point(137, 78);
            this.labelmcaudal.Name = "labelmcaudal";
            this.labelmcaudal.Size = new System.Drawing.Size(81, 18);
            this.labelmcaudal.TabIndex = 13;
            this.labelmcaudal.Text = "mcaudal";
            // 
            // labelncaudal
            // 
            this.labelncaudal.AutoSize = true;
            this.labelncaudal.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelncaudal.Location = new System.Drawing.Point(137, 117);
            this.labelncaudal.Name = "labelncaudal";
            this.labelncaudal.Size = new System.Drawing.Size(76, 18);
            this.labelncaudal.TabIndex = 14;
            this.labelncaudal.Text = "ncaudal";
            // 
            // labelmrpm
            // 
            this.labelmrpm.AutoSize = true;
            this.labelmrpm.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelmrpm.Location = new System.Drawing.Point(405, 78);
            this.labelmrpm.Name = "labelmrpm";
            this.labelmrpm.Size = new System.Drawing.Size(59, 18);
            this.labelmrpm.TabIndex = 15;
            this.labelmrpm.Text = "mrpm";
            // 
            // labelnrpm
            // 
            this.labelnrpm.AutoSize = true;
            this.labelnrpm.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelnrpm.Location = new System.Drawing.Point(405, 117);
            this.labelnrpm.Name = "labelnrpm";
            this.labelnrpm.Size = new System.Drawing.Size(54, 18);
            this.labelnrpm.TabIndex = 16;
            this.labelnrpm.Text = "nrpm";
            // 
            // trackBarV
            // 
            this.trackBarV.Location = new System.Drawing.Point(12, 35);
            this.trackBarV.Name = "trackBarV";
            this.trackBarV.Size = new System.Drawing.Size(536, 45);
            this.trackBarV.TabIndex = 17;
            this.trackBarV.Scroll += new System.EventHandler(this.trackBarV_Scroll);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.labelCaudal, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.labelmcaudal, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelncaudal, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelrpm, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.labelmrpm, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelnrpm, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.label2, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.label4, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.label5, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 208);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(536, 157);
            this.tableLayoutPanel1.TabIndex = 18;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(3, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 18);
            this.label1.TabIndex = 17;
            this.label1.Text = "caudal";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(3, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 18);
            this.label3.TabIndex = 19;
            this.label3.Text = "mcaudal";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(271, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 18);
            this.label2.TabIndex = 18;
            this.label2.Text = "rpm";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(271, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 18);
            this.label4.TabIndex = 20;
            this.label4.Text = "mrpm";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label5.Location = new System.Drawing.Point(271, 117);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 18);
            this.label5.TabIndex = 21;
            this.label5.Text = "nrpm";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(3, 117);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 18);
            this.label6.TabIndex = 22;
            this.label6.Text = "ncaudal";
            // 
            // buttonCalibratePump
            // 
            this.buttonCalibratePump.Location = new System.Drawing.Point(388, 140);
            this.buttonCalibratePump.Name = "buttonCalibratePump";
            this.buttonCalibratePump.Size = new System.Drawing.Size(160, 62);
            this.buttonCalibratePump.TabIndex = 19;
            this.buttonCalibratePump.Text = "CALIBRAR";
            this.buttonCalibratePump.UseVisualStyleBackColor = true;
            this.buttonCalibratePump.Click += new System.EventHandler(this.buttonCalibratePump_Click);
            // 
            // frmTestBombaVaciado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(563, 371);
            this.Controls.Add(this.buttonCalibratePump);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.trackBarV);
            this.Controls.Add(this.labelNombre);
            this.Controls.Add(this.textBoxVoltaje);
            this.Controls.Add(this.buttonStop);
            this.Controls.Add(this.buttonStart);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmTestBombaVaciado";
            this.Text = "Bomba vaciado";
            ((System.ComponentModel.ISupportInitialize)(this.trackBarV)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.TextBox textBoxVoltaje;
        private System.Windows.Forms.Label labelNombre;
        private System.Windows.Forms.Label labelCaudal;
        private System.Windows.Forms.Label labelrpm;
        private System.Windows.Forms.Label labelmcaudal;
        private System.Windows.Forms.Label labelncaudal;
        private System.Windows.Forms.Label labelmrpm;
        private System.Windows.Forms.Label labelnrpm;
        private System.Windows.Forms.TrackBar trackBarV;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonCalibratePump;
    }
}