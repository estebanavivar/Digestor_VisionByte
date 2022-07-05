namespace Digestor_Suplente_y_Colon
{
    partial class frmSeleccion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSeleccion));
            this.buttonDigestor = new System.Windows.Forms.Button();
            this.buttonColon = new System.Windows.Forms.Button();
            this.buttonDigestorColon = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonDigestor
            // 
            this.buttonDigestor.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonDigestor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDigestor.Location = new System.Drawing.Point(12, 117);
            this.buttonDigestor.Name = "buttonDigestor";
            this.buttonDigestor.Size = new System.Drawing.Size(160, 148);
            this.buttonDigestor.TabIndex = 15;
            this.buttonDigestor.Text = "Digestor";
            this.buttonDigestor.UseVisualStyleBackColor = false;
            this.buttonDigestor.Click += new System.EventHandler(this.buttonDigestor_Click);
            // 
            // buttonColon
            // 
            this.buttonColon.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonColon.Enabled = false;
            this.buttonColon.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonColon.Location = new System.Drawing.Point(187, 117);
            this.buttonColon.Name = "buttonColon";
            this.buttonColon.Size = new System.Drawing.Size(160, 148);
            this.buttonColon.TabIndex = 16;
            this.buttonColon.Text = "Colon";
            this.buttonColon.UseVisualStyleBackColor = false;
            this.buttonColon.Click += new System.EventHandler(this.buttonColon_Click);
            // 
            // buttonDigestorColon
            // 
            this.buttonDigestorColon.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonDigestorColon.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDigestorColon.Location = new System.Drawing.Point(379, 117);
            this.buttonDigestorColon.Name = "buttonDigestorColon";
            this.buttonDigestorColon.Size = new System.Drawing.Size(160, 148);
            this.buttonDigestorColon.TabIndex = 17;
            this.buttonDigestorColon.Text = "Digestor + Colon";
            this.buttonDigestorColon.UseVisualStyleBackColor = false;
            this.buttonDigestorColon.Click += new System.EventHandler(this.buttonDigestorColon_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(527, 81);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            // 
            // frmSeleccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(551, 277);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.buttonDigestorColon);
            this.Controls.Add(this.buttonColon);
            this.Controls.Add(this.buttonDigestor);
            this.Name = "frmSeleccion";
            this.Text = "DIGESTOR SUPLENTE + COLON";
            this.Load += new System.EventHandler(this.frmSeleccion_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmSeleccion_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonDigestor;
        private System.Windows.Forms.Button buttonColon;
        private System.Windows.Forms.Button buttonDigestorColon;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}