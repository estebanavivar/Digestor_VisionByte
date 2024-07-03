
namespace PortavoClient
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnIniciar = new System.Windows.Forms.Button();
            this.txtResultados1 = new System.Windows.Forms.TextBox();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.btnIniciarTimer = new System.Windows.Forms.Button();
            this.nudSegundos = new System.Windows.Forms.NumericUpDown();
            this.txtRespIniciar = new System.Windows.Forms.TextBox();
            this.btnNumeroDispositivos = new System.Windows.Forms.Button();
            this.txtRespNumeroDispositivos = new System.Windows.Forms.TextBox();
            this.btnListadoDispositivos = new System.Windows.Forms.Button();
            this.txtListadoDispositivos = new System.Windows.Forms.TextBox();
            this.btnConectar = new System.Windows.Forms.Button();
            this.txtSerialDispositivo1 = new System.Windows.Forms.TextBox();
            this.txtHandleDispositivo1 = new System.Windows.Forms.TextBox();
            this.btnPausarTimer = new System.Windows.Forms.Button();
            this.txtHandleDispositivo2 = new System.Windows.Forms.TextBox();
            this.txtSerialDispositivo2 = new System.Windows.Forms.TextBox();
            this.txtResultados2 = new System.Windows.Forms.TextBox();
            this.txtHandleDispositivo3 = new System.Windows.Forms.TextBox();
            this.txtSerialDispositivo3 = new System.Windows.Forms.TextBox();
            this.txtResultados3 = new System.Windows.Forms.TextBox();
            this.txtHandleDispositivo4 = new System.Windows.Forms.TextBox();
            this.txtSerialDispositivo4 = new System.Windows.Forms.TextBox();
            this.txtResultados4 = new System.Windows.Forms.TextBox();
            this.txtHandleDispositivo5 = new System.Windows.Forms.TextBox();
            this.txtSerialDispositivo5 = new System.Windows.Forms.TextBox();
            this.txtResultados5 = new System.Windows.Forms.TextBox();
            this.txtResDes5 = new System.Windows.Forms.TextBox();
            this.txtResDes4 = new System.Windows.Forms.TextBox();
            this.txtResDes3 = new System.Windows.Forms.TextBox();
            this.txtResDes2 = new System.Windows.Forms.TextBox();
            this.txtResDes1 = new System.Windows.Forms.TextBox();
            this.btnReiniciar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudSegundos)).BeginInit();
            this.SuspendLayout();
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(12, 46);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(157, 23);
            this.btnIniciar.TabIndex = 0;
            this.btnIniciar.Text = "Iniciar libreria";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // txtResultados1
            // 
            this.txtResultados1.Location = new System.Drawing.Point(12, 263);
            this.txtResultados1.Multiline = true;
            this.txtResultados1.Name = "txtResultados1";
            this.txtResultados1.Size = new System.Drawing.Size(122, 141);
            this.txtResultados1.TabIndex = 1;
            // 
            // btnDesconectar
            // 
            this.btnDesconectar.Location = new System.Drawing.Point(175, 133);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(157, 23);
            this.btnDesconectar.TabIndex = 2;
            this.btnDesconectar.Text = "Desconectar";
            this.btnDesconectar.UseVisualStyleBackColor = true;
            this.btnDesconectar.Click += new System.EventHandler(this.btnDesconectar_Click);
            // 
            // btnIniciarTimer
            // 
            this.btnIniciarTimer.Location = new System.Drawing.Point(338, 133);
            this.btnIniciarTimer.Name = "btnIniciarTimer";
            this.btnIniciarTimer.Size = new System.Drawing.Size(154, 23);
            this.btnIniciarTimer.TabIndex = 9;
            this.btnIniciarTimer.Text = "Iniciar Timer";
            this.btnIniciarTimer.UseVisualStyleBackColor = true;
            this.btnIniciarTimer.Click += new System.EventHandler(this.btnIniciarTimer_Click);
            // 
            // nudSegundos
            // 
            this.nudSegundos.Location = new System.Drawing.Point(498, 133);
            this.nudSegundos.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudSegundos.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSegundos.Name = "nudSegundos";
            this.nudSegundos.Size = new System.Drawing.Size(62, 20);
            this.nudSegundos.TabIndex = 10;
            this.nudSegundos.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtRespIniciar
            // 
            this.txtRespIniciar.Location = new System.Drawing.Point(175, 49);
            this.txtRespIniciar.Name = "txtRespIniciar";
            this.txtRespIniciar.Size = new System.Drawing.Size(533, 20);
            this.txtRespIniciar.TabIndex = 11;
            // 
            // btnNumeroDispositivos
            // 
            this.btnNumeroDispositivos.Location = new System.Drawing.Point(12, 75);
            this.btnNumeroDispositivos.Name = "btnNumeroDispositivos";
            this.btnNumeroDispositivos.Size = new System.Drawing.Size(157, 23);
            this.btnNumeroDispositivos.TabIndex = 12;
            this.btnNumeroDispositivos.Text = "Numero dispositivos";
            this.btnNumeroDispositivos.UseVisualStyleBackColor = true;
            this.btnNumeroDispositivos.Click += new System.EventHandler(this.btnNumeroDispositivos_Click);
            // 
            // txtRespNumeroDispositivos
            // 
            this.txtRespNumeroDispositivos.Location = new System.Drawing.Point(175, 77);
            this.txtRespNumeroDispositivos.Name = "txtRespNumeroDispositivos";
            this.txtRespNumeroDispositivos.Size = new System.Drawing.Size(533, 20);
            this.txtRespNumeroDispositivos.TabIndex = 13;
            // 
            // btnListadoDispositivos
            // 
            this.btnListadoDispositivos.Location = new System.Drawing.Point(12, 104);
            this.btnListadoDispositivos.Name = "btnListadoDispositivos";
            this.btnListadoDispositivos.Size = new System.Drawing.Size(157, 23);
            this.btnListadoDispositivos.TabIndex = 14;
            this.btnListadoDispositivos.Text = "Listado dispositivos";
            this.btnListadoDispositivos.UseVisualStyleBackColor = true;
            this.btnListadoDispositivos.Click += new System.EventHandler(this.btnListadoDispositivos_Click);
            // 
            // txtListadoDispositivos
            // 
            this.txtListadoDispositivos.Location = new System.Drawing.Point(175, 107);
            this.txtListadoDispositivos.Name = "txtListadoDispositivos";
            this.txtListadoDispositivos.Size = new System.Drawing.Size(533, 20);
            this.txtListadoDispositivos.TabIndex = 15;
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(12, 133);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(157, 23);
            this.btnConectar.TabIndex = 16;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = true;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // txtSerialDispositivo1
            // 
            this.txtSerialDispositivo1.Location = new System.Drawing.Point(12, 180);
            this.txtSerialDispositivo1.Name = "txtSerialDispositivo1";
            this.txtSerialDispositivo1.Size = new System.Drawing.Size(122, 20);
            this.txtSerialDispositivo1.TabIndex = 17;
            this.txtSerialDispositivo1.Text = "2425847";
            // 
            // txtHandleDispositivo1
            // 
            this.txtHandleDispositivo1.Location = new System.Drawing.Point(12, 206);
            this.txtHandleDispositivo1.Name = "txtHandleDispositivo1";
            this.txtHandleDispositivo1.Size = new System.Drawing.Size(122, 20);
            this.txtHandleDispositivo1.TabIndex = 19;
            // 
            // btnPausarTimer
            // 
            this.btnPausarTimer.Location = new System.Drawing.Point(566, 133);
            this.btnPausarTimer.Name = "btnPausarTimer";
            this.btnPausarTimer.Size = new System.Drawing.Size(142, 23);
            this.btnPausarTimer.TabIndex = 21;
            this.btnPausarTimer.Text = "Pausar Timer";
            this.btnPausarTimer.UseVisualStyleBackColor = true;
            this.btnPausarTimer.Click += new System.EventHandler(this.btnPausarTimer_Click);
            // 
            // txtHandleDispositivo2
            // 
            this.txtHandleDispositivo2.Location = new System.Drawing.Point(155, 206);
            this.txtHandleDispositivo2.Name = "txtHandleDispositivo2";
            this.txtHandleDispositivo2.Size = new System.Drawing.Size(122, 20);
            this.txtHandleDispositivo2.TabIndex = 25;
            // 
            // txtSerialDispositivo2
            // 
            this.txtSerialDispositivo2.Location = new System.Drawing.Point(155, 180);
            this.txtSerialDispositivo2.Name = "txtSerialDispositivo2";
            this.txtSerialDispositivo2.Size = new System.Drawing.Size(122, 20);
            this.txtSerialDispositivo2.TabIndex = 24;
            this.txtSerialDispositivo2.Text = "2425857";
            // 
            // txtResultados2
            // 
            this.txtResultados2.Location = new System.Drawing.Point(155, 263);
            this.txtResultados2.Multiline = true;
            this.txtResultados2.Name = "txtResultados2";
            this.txtResultados2.Size = new System.Drawing.Size(122, 141);
            this.txtResultados2.TabIndex = 23;
            // 
            // txtHandleDispositivo3
            // 
            this.txtHandleDispositivo3.Location = new System.Drawing.Point(297, 206);
            this.txtHandleDispositivo3.Name = "txtHandleDispositivo3";
            this.txtHandleDispositivo3.Size = new System.Drawing.Size(122, 20);
            this.txtHandleDispositivo3.TabIndex = 28;
            // 
            // txtSerialDispositivo3
            // 
            this.txtSerialDispositivo3.Location = new System.Drawing.Point(297, 180);
            this.txtSerialDispositivo3.Name = "txtSerialDispositivo3";
            this.txtSerialDispositivo3.Size = new System.Drawing.Size(122, 20);
            this.txtSerialDispositivo3.TabIndex = 27;
            this.txtSerialDispositivo3.Text = "2425851";
            // 
            // txtResultados3
            // 
            this.txtResultados3.Location = new System.Drawing.Point(297, 263);
            this.txtResultados3.Multiline = true;
            this.txtResultados3.Name = "txtResultados3";
            this.txtResultados3.Size = new System.Drawing.Size(122, 141);
            this.txtResultados3.TabIndex = 26;
            // 
            // txtHandleDispositivo4
            // 
            this.txtHandleDispositivo4.Location = new System.Drawing.Point(443, 206);
            this.txtHandleDispositivo4.Name = "txtHandleDispositivo4";
            this.txtHandleDispositivo4.Size = new System.Drawing.Size(122, 20);
            this.txtHandleDispositivo4.TabIndex = 31;
            // 
            // txtSerialDispositivo4
            // 
            this.txtSerialDispositivo4.Location = new System.Drawing.Point(443, 180);
            this.txtSerialDispositivo4.Name = "txtSerialDispositivo4";
            this.txtSerialDispositivo4.Size = new System.Drawing.Size(122, 20);
            this.txtSerialDispositivo4.TabIndex = 30;
            this.txtSerialDispositivo4.Text = "2425856";
            // 
            // txtResultados4
            // 
            this.txtResultados4.Location = new System.Drawing.Point(443, 263);
            this.txtResultados4.Multiline = true;
            this.txtResultados4.Name = "txtResultados4";
            this.txtResultados4.Size = new System.Drawing.Size(122, 141);
            this.txtResultados4.TabIndex = 29;
            // 
            // txtHandleDispositivo5
            // 
            this.txtHandleDispositivo5.Location = new System.Drawing.Point(586, 206);
            this.txtHandleDispositivo5.Name = "txtHandleDispositivo5";
            this.txtHandleDispositivo5.Size = new System.Drawing.Size(122, 20);
            this.txtHandleDispositivo5.TabIndex = 34;
            // 
            // txtSerialDispositivo5
            // 
            this.txtSerialDispositivo5.Location = new System.Drawing.Point(586, 180);
            this.txtSerialDispositivo5.Name = "txtSerialDispositivo5";
            this.txtSerialDispositivo5.Size = new System.Drawing.Size(122, 20);
            this.txtSerialDispositivo5.TabIndex = 33;
            this.txtSerialDispositivo5.Text = "2425848";
            // 
            // txtResultados5
            // 
            this.txtResultados5.Location = new System.Drawing.Point(586, 263);
            this.txtResultados5.Multiline = true;
            this.txtResultados5.Name = "txtResultados5";
            this.txtResultados5.Size = new System.Drawing.Size(122, 141);
            this.txtResultados5.TabIndex = 32;
            // 
            // txtResDes5
            // 
            this.txtResDes5.Location = new System.Drawing.Point(586, 232);
            this.txtResDes5.Name = "txtResDes5";
            this.txtResDes5.Size = new System.Drawing.Size(122, 20);
            this.txtResDes5.TabIndex = 39;
            // 
            // txtResDes4
            // 
            this.txtResDes4.Location = new System.Drawing.Point(443, 232);
            this.txtResDes4.Name = "txtResDes4";
            this.txtResDes4.Size = new System.Drawing.Size(122, 20);
            this.txtResDes4.TabIndex = 38;
            // 
            // txtResDes3
            // 
            this.txtResDes3.Location = new System.Drawing.Point(297, 232);
            this.txtResDes3.Name = "txtResDes3";
            this.txtResDes3.Size = new System.Drawing.Size(122, 20);
            this.txtResDes3.TabIndex = 37;
            // 
            // txtResDes2
            // 
            this.txtResDes2.Location = new System.Drawing.Point(155, 232);
            this.txtResDes2.Name = "txtResDes2";
            this.txtResDes2.Size = new System.Drawing.Size(122, 20);
            this.txtResDes2.TabIndex = 36;
            // 
            // txtResDes1
            // 
            this.txtResDes1.Location = new System.Drawing.Point(12, 232);
            this.txtResDes1.Name = "txtResDes1";
            this.txtResDes1.Size = new System.Drawing.Size(122, 20);
            this.txtResDes1.TabIndex = 35;
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Location = new System.Drawing.Point(262, 12);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(157, 23);
            this.btnReiniciar.TabIndex = 40;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(725, 416);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.txtResDes5);
            this.Controls.Add(this.txtResDes4);
            this.Controls.Add(this.txtResDes3);
            this.Controls.Add(this.txtResDes2);
            this.Controls.Add(this.txtResDes1);
            this.Controls.Add(this.txtHandleDispositivo5);
            this.Controls.Add(this.txtSerialDispositivo5);
            this.Controls.Add(this.txtResultados5);
            this.Controls.Add(this.txtHandleDispositivo4);
            this.Controls.Add(this.txtSerialDispositivo4);
            this.Controls.Add(this.txtResultados4);
            this.Controls.Add(this.txtHandleDispositivo3);
            this.Controls.Add(this.txtSerialDispositivo3);
            this.Controls.Add(this.txtResultados3);
            this.Controls.Add(this.txtHandleDispositivo2);
            this.Controls.Add(this.txtSerialDispositivo2);
            this.Controls.Add(this.txtResultados2);
            this.Controls.Add(this.btnPausarTimer);
            this.Controls.Add(this.txtHandleDispositivo1);
            this.Controls.Add(this.txtSerialDispositivo1);
            this.Controls.Add(this.btnConectar);
            this.Controls.Add(this.txtListadoDispositivos);
            this.Controls.Add(this.btnListadoDispositivos);
            this.Controls.Add(this.txtRespNumeroDispositivos);
            this.Controls.Add(this.btnNumeroDispositivos);
            this.Controls.Add(this.txtRespIniciar);
            this.Controls.Add(this.nudSegundos);
            this.Controls.Add(this.btnIniciarTimer);
            this.Controls.Add(this.btnDesconectar);
            this.Controls.Add(this.txtResultados1);
            this.Controls.Add(this.btnIniciar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudSegundos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.TextBox txtResultados1;
        private System.Windows.Forms.Button btnDesconectar;
        private System.Windows.Forms.Button btnIniciarTimer;
        private System.Windows.Forms.NumericUpDown nudSegundos;
        private System.Windows.Forms.TextBox txtRespIniciar;
        private System.Windows.Forms.Button btnNumeroDispositivos;
        private System.Windows.Forms.TextBox txtRespNumeroDispositivos;
        private System.Windows.Forms.Button btnListadoDispositivos;
        private System.Windows.Forms.TextBox txtListadoDispositivos;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.TextBox txtSerialDispositivo1;
        private System.Windows.Forms.TextBox txtHandleDispositivo1;
        private System.Windows.Forms.Button btnPausarTimer;
        private System.Windows.Forms.TextBox txtHandleDispositivo2;
        private System.Windows.Forms.TextBox txtSerialDispositivo2;
        private System.Windows.Forms.TextBox txtResultados2;
        private System.Windows.Forms.TextBox txtHandleDispositivo3;
        private System.Windows.Forms.TextBox txtSerialDispositivo3;
        private System.Windows.Forms.TextBox txtResultados3;
        private System.Windows.Forms.TextBox txtHandleDispositivo4;
        private System.Windows.Forms.TextBox txtSerialDispositivo4;
        private System.Windows.Forms.TextBox txtResultados4;
        private System.Windows.Forms.TextBox txtHandleDispositivo5;
        private System.Windows.Forms.TextBox txtSerialDispositivo5;
        private System.Windows.Forms.TextBox txtResultados5;
        private System.Windows.Forms.TextBox txtResDes5;
        private System.Windows.Forms.TextBox txtResDes4;
        private System.Windows.Forms.TextBox txtResDes3;
        private System.Windows.Forms.TextBox txtResDes2;
        private System.Windows.Forms.TextBox txtResDes1;
        private System.Windows.Forms.Button btnReiniciar;
    }
}

