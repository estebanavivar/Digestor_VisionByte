namespace Digestor_Suplente_y_Colon
{
    partial class frmTestDigestorSuplente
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTestDigestorSuplente));
            this.zedGraphControlPHE = new ZedGraph.ZedGraphControl();
            this.zedGraphControlPHI = new ZedGraph.ZedGraphControl();
            this.timerT = new System.Windows.Forms.Timer(this.components);
            this.buttonSTART = new System.Windows.Forms.Button();
            this.buttonSTOP = new System.Windows.Forms.Button();
            this.groupBoxEstomago = new System.Windows.Forms.GroupBox();
            this.buttonPepsina = new System.Windows.Forms.Button();
            this.buttonBombaHCl = new System.Windows.Forms.Button();
            this.buttonBombaCultivo = new System.Windows.Forms.Button();
            this.labelControlActivoE = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.labelTipoControlE = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.labelPHE = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.labelPHEref = new System.Windows.Forms.Label();
            this.groupBoxIntestino = new System.Windows.Forms.GroupBox();
            this.buttonNaOH = new System.Windows.Forms.Button();
            this.buttonPancreatina = new System.Windows.Forms.Button();
            this.label18 = new System.Windows.Forms.Label();
            this.labelControlActivoI = new System.Windows.Forms.Label();
            this.labelTipoControlI = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.labelPHI = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.labelPHIref = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.labelT = new System.Windows.Forms.Label();
            this.labelAcciones = new System.Windows.Forms.Label();
            this.buttonMODO = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.labelCiclo = new System.Windows.Forms.Label();
            this.labelminutes = new System.Windows.Forms.Label();
            this.labelhora = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.labelHoraInicio = new System.Windows.Forms.Label();
            this.labelInicioCiclo = new System.Windows.Forms.Label();
            this.labelFinCiclo = new System.Windows.Forms.Label();
            this.buttonNiñoAdulto = new System.Windows.Forms.Button();
            this.buttonTrasvaseE_I = new System.Windows.Forms.Button();
            this.groupboxSTARTSTOP = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBoxAcciones = new System.Windows.Forms.GroupBox();
            this.groupBoxConfiguracion = new System.Windows.Forms.GroupBox();
            this.buttonConfigurar = new System.Windows.Forms.Button();
            this.groupBoxHoras = new System.Windows.Forms.GroupBox();
            this.groupBoxPC = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonBloqueo = new System.Windows.Forms.Button();
            this.timerRefresco = new System.Windows.Forms.Timer(this.components);
            this.groupBoxEstomago.SuspendLayout();
            this.groupBoxIntestino.SuspendLayout();
            this.groupboxSTARTSTOP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBoxAcciones.SuspendLayout();
            this.groupBoxConfiguracion.SuspendLayout();
            this.groupBoxHoras.SuspendLayout();
            this.groupBoxPC.SuspendLayout();
            this.SuspendLayout();
            // 
            // zedGraphControlPHE
            // 
            this.zedGraphControlPHE.Location = new System.Drawing.Point(6, 19);
            this.zedGraphControlPHE.Name = "zedGraphControlPHE";
            this.zedGraphControlPHE.ScrollGrace = 0;
            this.zedGraphControlPHE.ScrollMaxX = 0;
            this.zedGraphControlPHE.ScrollMaxY = 0;
            this.zedGraphControlPHE.ScrollMaxY2 = 0;
            this.zedGraphControlPHE.ScrollMinX = 0;
            this.zedGraphControlPHE.ScrollMinY = 0;
            this.zedGraphControlPHE.ScrollMinY2 = 0;
            this.zedGraphControlPHE.Size = new System.Drawing.Size(370, 205);
            this.zedGraphControlPHE.TabIndex = 0;
            // 
            // zedGraphControlPHI
            // 
            this.zedGraphControlPHI.Location = new System.Drawing.Point(6, 19);
            this.zedGraphControlPHI.Name = "zedGraphControlPHI";
            this.zedGraphControlPHI.ScrollGrace = 0;
            this.zedGraphControlPHI.ScrollMaxX = 0;
            this.zedGraphControlPHI.ScrollMaxY = 0;
            this.zedGraphControlPHI.ScrollMaxY2 = 0;
            this.zedGraphControlPHI.ScrollMinX = 0;
            this.zedGraphControlPHI.ScrollMinY = 0;
            this.zedGraphControlPHI.ScrollMinY2 = 0;
            this.zedGraphControlPHI.Size = new System.Drawing.Size(370, 205);
            this.zedGraphControlPHI.TabIndex = 1;
            // 
            // timerT
            // 
            this.timerT.Interval = 1000;
            this.timerT.Tick += new System.EventHandler(this.timerT_Tick);
            // 
            // buttonSTART
            // 
            this.buttonSTART.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonSTART.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSTART.Location = new System.Drawing.Point(11, 19);
            this.buttonSTART.Name = "buttonSTART";
            this.buttonSTART.Size = new System.Drawing.Size(172, 72);
            this.buttonSTART.TabIndex = 2;
            this.buttonSTART.Text = "START";
            this.buttonSTART.UseVisualStyleBackColor = false;
            this.buttonSTART.Click += new System.EventHandler(this.buttonSTART_Click);
            // 
            // buttonSTOP
            // 
            this.buttonSTOP.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonSTOP.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSTOP.Location = new System.Drawing.Point(220, 19);
            this.buttonSTOP.Name = "buttonSTOP";
            this.buttonSTOP.Size = new System.Drawing.Size(172, 72);
            this.buttonSTOP.TabIndex = 3;
            this.buttonSTOP.Text = "STOP";
            this.buttonSTOP.UseVisualStyleBackColor = false;
            this.buttonSTOP.Click += new System.EventHandler(this.buttonSTOP_Click);
            // 
            // groupBoxEstomago
            // 
            this.groupBoxEstomago.Controls.Add(this.buttonPepsina);
            this.groupBoxEstomago.Controls.Add(this.buttonBombaHCl);
            this.groupBoxEstomago.Controls.Add(this.buttonBombaCultivo);
            this.groupBoxEstomago.Controls.Add(this.labelControlActivoE);
            this.groupBoxEstomago.Controls.Add(this.label17);
            this.groupBoxEstomago.Controls.Add(this.labelTipoControlE);
            this.groupBoxEstomago.Controls.Add(this.label16);
            this.groupBoxEstomago.Controls.Add(this.labelPHE);
            this.groupBoxEstomago.Controls.Add(this.label15);
            this.groupBoxEstomago.Controls.Add(this.label6);
            this.groupBoxEstomago.Controls.Add(this.labelPHEref);
            this.groupBoxEstomago.Controls.Add(this.zedGraphControlPHE);
            this.groupBoxEstomago.Location = new System.Drawing.Point(12, 189);
            this.groupBoxEstomago.Name = "groupBoxEstomago";
            this.groupBoxEstomago.Size = new System.Drawing.Size(398, 473);
            this.groupBoxEstomago.TabIndex = 4;
            this.groupBoxEstomago.TabStop = false;
            this.groupBoxEstomago.Text = "ESTÓMAGO";
            // 
            // buttonPepsina
            // 
            this.buttonPepsina.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonPepsina.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPepsina.Location = new System.Drawing.Point(207, 345);
            this.buttonPepsina.Name = "buttonPepsina";
            this.buttonPepsina.Size = new System.Drawing.Size(92, 89);
            this.buttonPepsina.TabIndex = 15;
            this.buttonPepsina.Text = "Bomba Pepsina";
            this.buttonPepsina.UseVisualStyleBackColor = false;
            // 
            // buttonBombaHCl
            // 
            this.buttonBombaHCl.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonBombaHCl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBombaHCl.Location = new System.Drawing.Point(109, 345);
            this.buttonBombaHCl.Name = "buttonBombaHCl";
            this.buttonBombaHCl.Size = new System.Drawing.Size(92, 89);
            this.buttonBombaHCl.TabIndex = 14;
            this.buttonBombaHCl.Text = "Bomba HCl";
            this.buttonBombaHCl.UseVisualStyleBackColor = false;
            this.buttonBombaHCl.Click += new System.EventHandler(this.buttonBombaHCl_Click);
            // 
            // buttonBombaCultivo
            // 
            this.buttonBombaCultivo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonBombaCultivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBombaCultivo.Location = new System.Drawing.Point(11, 345);
            this.buttonBombaCultivo.Name = "buttonBombaCultivo";
            this.buttonBombaCultivo.Size = new System.Drawing.Size(92, 89);
            this.buttonBombaCultivo.TabIndex = 13;
            this.buttonBombaCultivo.Text = "Bomba Cultivo";
            this.buttonBombaCultivo.UseVisualStyleBackColor = false;
            this.buttonBombaCultivo.Click += new System.EventHandler(this.buttonBombaCultivo_Click);
            // 
            // labelControlActivoE
            // 
            this.labelControlActivoE.AutoSize = true;
            this.labelControlActivoE.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControlActivoE.ForeColor = System.Drawing.Color.Black;
            this.labelControlActivoE.Location = new System.Drawing.Point(191, 271);
            this.labelControlActivoE.Name = "labelControlActivoE";
            this.labelControlActivoE.Size = new System.Drawing.Size(68, 25);
            this.labelControlActivoE.TabIndex = 12;
            this.labelControlActivoE.Text = "false";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label17.Location = new System.Drawing.Point(6, 271);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(177, 25);
            this.label17.TabIndex = 11;
            this.label17.Text = "Control Activo";
            // 
            // labelTipoControlE
            // 
            this.labelTipoControlE.AutoSize = true;
            this.labelTipoControlE.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTipoControlE.ForeColor = System.Drawing.Color.Black;
            this.labelTipoControlE.Location = new System.Drawing.Point(191, 306);
            this.labelTipoControlE.Name = "labelTipoControlE";
            this.labelTipoControlE.Size = new System.Drawing.Size(68, 25);
            this.labelTipoControlE.TabIndex = 10;
            this.labelTipoControlE.Text = "false";
            this.labelTipoControlE.Click += new System.EventHandler(this.labelTipoControlE_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label16.Location = new System.Drawing.Point(6, 306);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(154, 25);
            this.label16.TabIndex = 9;
            this.label16.Text = "Tipo Control";
            // 
            // labelPHE
            // 
            this.labelPHE.AutoSize = true;
            this.labelPHE.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPHE.ForeColor = System.Drawing.Color.Black;
            this.labelPHE.Location = new System.Drawing.Point(75, 238);
            this.labelPHE.Name = "labelPHE";
            this.labelPHE.Size = new System.Drawing.Size(59, 25);
            this.labelPHE.TabIndex = 8;
            this.labelPHE.Text = "PHE";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label15.Location = new System.Drawing.Point(6, 238);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(59, 25);
            this.label15.TabIndex = 7;
            this.label15.Text = "PHE";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(191, 238);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 25);
            this.label6.TabIndex = 6;
            this.label6.Text = "PHEref";
            // 
            // labelPHEref
            // 
            this.labelPHEref.AutoSize = true;
            this.labelPHEref.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPHEref.ForeColor = System.Drawing.Color.Black;
            this.labelPHEref.Location = new System.Drawing.Point(284, 238);
            this.labelPHEref.Name = "labelPHEref";
            this.labelPHEref.Size = new System.Drawing.Size(92, 25);
            this.labelPHEref.TabIndex = 1;
            this.labelPHEref.Text = "PHEref";
            // 
            // groupBoxIntestino
            // 
            this.groupBoxIntestino.Controls.Add(this.buttonNaOH);
            this.groupBoxIntestino.Controls.Add(this.buttonPancreatina);
            this.groupBoxIntestino.Controls.Add(this.label18);
            this.groupBoxIntestino.Controls.Add(this.labelControlActivoI);
            this.groupBoxIntestino.Controls.Add(this.labelTipoControlI);
            this.groupBoxIntestino.Controls.Add(this.label21);
            this.groupBoxIntestino.Controls.Add(this.labelPHI);
            this.groupBoxIntestino.Controls.Add(this.label23);
            this.groupBoxIntestino.Controls.Add(this.label24);
            this.groupBoxIntestino.Controls.Add(this.labelPHIref);
            this.groupBoxIntestino.Controls.Add(this.zedGraphControlPHI);
            this.groupBoxIntestino.Location = new System.Drawing.Point(416, 189);
            this.groupBoxIntestino.Name = "groupBoxIntestino";
            this.groupBoxIntestino.Size = new System.Drawing.Size(393, 473);
            this.groupBoxIntestino.TabIndex = 5;
            this.groupBoxIntestino.TabStop = false;
            this.groupBoxIntestino.Text = "INTESTINO";
            // 
            // buttonNaOH
            // 
            this.buttonNaOH.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonNaOH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonNaOH.Location = new System.Drawing.Point(292, 345);
            this.buttonNaOH.Name = "buttonNaOH";
            this.buttonNaOH.Size = new System.Drawing.Size(92, 89);
            this.buttonNaOH.TabIndex = 24;
            this.buttonNaOH.Text = "Bomba NaOH";
            this.buttonNaOH.UseVisualStyleBackColor = false;
            this.buttonNaOH.Click += new System.EventHandler(this.buttonNaOH_Click);
            // 
            // buttonPancreatina
            // 
            this.buttonPancreatina.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonPancreatina.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPancreatina.Location = new System.Drawing.Point(194, 345);
            this.buttonPancreatina.Name = "buttonPancreatina";
            this.buttonPancreatina.Size = new System.Drawing.Size(92, 89);
            this.buttonPancreatina.TabIndex = 23;
            this.buttonPancreatina.Text = "Bomba Pancreatina";
            this.buttonPancreatina.UseVisualStyleBackColor = false;
            this.buttonPancreatina.Click += new System.EventHandler(this.buttonPancreatina_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label18.Location = new System.Drawing.Point(1, 271);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(177, 25);
            this.label18.TabIndex = 22;
            this.label18.Text = "Control Activo";
            // 
            // labelControlActivoI
            // 
            this.labelControlActivoI.AutoSize = true;
            this.labelControlActivoI.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControlActivoI.ForeColor = System.Drawing.Color.Black;
            this.labelControlActivoI.Location = new System.Drawing.Point(186, 271);
            this.labelControlActivoI.Name = "labelControlActivoI";
            this.labelControlActivoI.Size = new System.Drawing.Size(68, 25);
            this.labelControlActivoI.TabIndex = 21;
            this.labelControlActivoI.Text = "false";
            // 
            // labelTipoControlI
            // 
            this.labelTipoControlI.AutoSize = true;
            this.labelTipoControlI.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTipoControlI.ForeColor = System.Drawing.Color.Black;
            this.labelTipoControlI.Location = new System.Drawing.Point(186, 306);
            this.labelTipoControlI.Name = "labelTipoControlI";
            this.labelTipoControlI.Size = new System.Drawing.Size(68, 25);
            this.labelTipoControlI.TabIndex = 20;
            this.labelTipoControlI.Text = "false";
            this.labelTipoControlI.Click += new System.EventHandler(this.labelTipoControlI_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label21.Location = new System.Drawing.Point(1, 306);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(154, 25);
            this.label21.TabIndex = 19;
            this.label21.Text = "Tipo Control";
            // 
            // labelPHI
            // 
            this.labelPHI.AutoSize = true;
            this.labelPHI.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPHI.ForeColor = System.Drawing.Color.Black;
            this.labelPHI.Location = new System.Drawing.Point(70, 238);
            this.labelPHI.Name = "labelPHI";
            this.labelPHI.Size = new System.Drawing.Size(56, 25);
            this.labelPHI.TabIndex = 18;
            this.labelPHI.Text = "PHI";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label23.Location = new System.Drawing.Point(1, 238);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(56, 25);
            this.label23.TabIndex = 17;
            this.label23.Text = "PHI";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label24.Location = new System.Drawing.Point(186, 238);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(92, 25);
            this.label24.TabIndex = 16;
            this.label24.Text = "PHEref";
            // 
            // labelPHIref
            // 
            this.labelPHIref.AutoSize = true;
            this.labelPHIref.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPHIref.ForeColor = System.Drawing.Color.Black;
            this.labelPHIref.Location = new System.Drawing.Point(279, 238);
            this.labelPHIref.Name = "labelPHIref";
            this.labelPHIref.Size = new System.Drawing.Size(92, 25);
            this.labelPHIref.TabIndex = 15;
            this.labelPHIref.Text = "PHEref";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(7, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(26, 25);
            this.label8.TabIndex = 10;
            this.label8.Text = "T";
            // 
            // labelT
            // 
            this.labelT.AutoSize = true;
            this.labelT.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelT.Location = new System.Drawing.Point(79, 35);
            this.labelT.Name = "labelT";
            this.labelT.Size = new System.Drawing.Size(26, 25);
            this.labelT.TabIndex = 11;
            this.labelT.Text = "T";
            // 
            // labelAcciones
            // 
            this.labelAcciones.AutoSize = true;
            this.labelAcciones.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAcciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.labelAcciones.Location = new System.Drawing.Point(37, 41);
            this.labelAcciones.Name = "labelAcciones";
            this.labelAcciones.Size = new System.Drawing.Size(52, 25);
            this.labelAcciones.TabIndex = 14;
            this.labelAcciones.Text = "Acc";
            // 
            // buttonMODO
            // 
            this.buttonMODO.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonMODO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonMODO.Location = new System.Drawing.Point(41, 19);
            this.buttonMODO.Name = "buttonMODO";
            this.buttonMODO.Size = new System.Drawing.Size(172, 72);
            this.buttonMODO.TabIndex = 15;
            this.buttonMODO.Text = "MODO RÁPIDO";
            this.buttonMODO.UseVisualStyleBackColor = false;
            this.buttonMODO.Click += new System.EventHandler(this.buttonMODO_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label11.Location = new System.Drawing.Point(6, 11);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(67, 25);
            this.label11.TabIndex = 16;
            this.label11.Text = "Ciclo";
            // 
            // labelCiclo
            // 
            this.labelCiclo.AutoSize = true;
            this.labelCiclo.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCiclo.Location = new System.Drawing.Point(77, 11);
            this.labelCiclo.Name = "labelCiclo";
            this.labelCiclo.Size = new System.Drawing.Size(67, 25);
            this.labelCiclo.TabIndex = 17;
            this.labelCiclo.Text = "Ciclo";
            // 
            // labelminutes
            // 
            this.labelminutes.AutoSize = true;
            this.labelminutes.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelminutes.ForeColor = System.Drawing.Color.Black;
            this.labelminutes.Location = new System.Drawing.Point(75, 62);
            this.labelminutes.Name = "labelminutes";
            this.labelminutes.Size = new System.Drawing.Size(56, 25);
            this.labelminutes.TabIndex = 18;
            this.labelminutes.Text = "min";
            // 
            // labelhora
            // 
            this.labelhora.AutoSize = true;
            this.labelhora.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelhora.Location = new System.Drawing.Point(6, 46);
            this.labelhora.Name = "labelhora";
            this.labelhora.Size = new System.Drawing.Size(68, 25);
            this.labelhora.TabIndex = 19;
            this.labelhora.Text = "Hora";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label10.Location = new System.Drawing.Point(3, 21);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(149, 25);
            this.label10.TabIndex = 20;
            this.label10.Text = "Hora Actual";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(6, 81);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(141, 25);
            this.label12.TabIndex = 21;
            this.label12.Text = "Hora Inicio";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label13.Location = new System.Drawing.Point(6, 141);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(209, 25);
            this.label13.TabIndex = 22;
            this.label13.Text = "Hora último ciclo";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label14.Location = new System.Drawing.Point(6, 200);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(170, 25);
            this.label14.TabIndex = 23;
            this.label14.Text = "Hora Fin ciclo";
            // 
            // labelHoraInicio
            // 
            this.labelHoraInicio.AutoSize = true;
            this.labelHoraInicio.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHoraInicio.Location = new System.Drawing.Point(6, 109);
            this.labelHoraInicio.Name = "labelHoraInicio";
            this.labelHoraInicio.Size = new System.Drawing.Size(141, 25);
            this.labelHoraInicio.TabIndex = 24;
            this.labelHoraInicio.Text = "Hora Inicio";
            // 
            // labelInicioCiclo
            // 
            this.labelInicioCiclo.AutoSize = true;
            this.labelInicioCiclo.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInicioCiclo.Location = new System.Drawing.Point(6, 170);
            this.labelInicioCiclo.Name = "labelInicioCiclo";
            this.labelInicioCiclo.Size = new System.Drawing.Size(209, 25);
            this.labelInicioCiclo.TabIndex = 25;
            this.labelInicioCiclo.Text = "Hora último ciclo";
            // 
            // labelFinCiclo
            // 
            this.labelFinCiclo.AutoSize = true;
            this.labelFinCiclo.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFinCiclo.Location = new System.Drawing.Point(6, 226);
            this.labelFinCiclo.Name = "labelFinCiclo";
            this.labelFinCiclo.Size = new System.Drawing.Size(177, 25);
            this.labelFinCiclo.TabIndex = 26;
            this.labelFinCiclo.Text = "Hora Fin  ciclo";
            // 
            // buttonNiñoAdulto
            // 
            this.buttonNiñoAdulto.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonNiñoAdulto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonNiñoAdulto.Location = new System.Drawing.Point(41, 103);
            this.buttonNiñoAdulto.Name = "buttonNiñoAdulto";
            this.buttonNiñoAdulto.Size = new System.Drawing.Size(172, 72);
            this.buttonNiñoAdulto.TabIndex = 27;
            this.buttonNiñoAdulto.Text = "ADULTO";
            this.buttonNiñoAdulto.UseVisualStyleBackColor = false;
            this.buttonNiñoAdulto.Click += new System.EventHandler(this.buttonNiñoAdulto_Click);
            // 
            // buttonTrasvaseE_I
            // 
            this.buttonTrasvaseE_I.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonTrasvaseE_I.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTrasvaseE_I.Location = new System.Drawing.Point(367, 534);
            this.buttonTrasvaseE_I.Name = "buttonTrasvaseE_I";
            this.buttonTrasvaseE_I.Size = new System.Drawing.Size(92, 89);
            this.buttonTrasvaseE_I.TabIndex = 25;
            this.buttonTrasvaseE_I.Text = "Bomba Trasvase";
            this.buttonTrasvaseE_I.UseVisualStyleBackColor = false;
            this.buttonTrasvaseE_I.Click += new System.EventHandler(this.buttonTrasvaseE_I_Click);
            // 
            // groupboxSTARTSTOP
            // 
            this.groupboxSTARTSTOP.Controls.Add(this.buttonSTART);
            this.groupboxSTARTSTOP.Controls.Add(this.buttonSTOP);
            this.groupboxSTARTSTOP.Location = new System.Drawing.Point(12, 86);
            this.groupboxSTARTSTOP.Name = "groupboxSTARTSTOP";
            this.groupboxSTARTSTOP.Size = new System.Drawing.Size(398, 97);
            this.groupboxSTARTSTOP.TabIndex = 29;
            this.groupboxSTARTSTOP.TabStop = false;
            this.groupboxSTARTSTOP.Text = "START/STOP";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-1, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(484, 81);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 30;
            this.pictureBox1.TabStop = false;
            // 
            // groupBoxAcciones
            // 
            this.groupBoxAcciones.Controls.Add(this.labelAcciones);
            this.groupBoxAcciones.Location = new System.Drawing.Point(422, 86);
            this.groupBoxAcciones.Name = "groupBoxAcciones";
            this.groupBoxAcciones.Size = new System.Drawing.Size(120, 97);
            this.groupBoxAcciones.TabIndex = 31;
            this.groupBoxAcciones.TabStop = false;
            this.groupBoxAcciones.Text = "Acciones";
            // 
            // groupBoxConfiguracion
            // 
            this.groupBoxConfiguracion.Controls.Add(this.buttonConfigurar);
            this.groupBoxConfiguracion.Controls.Add(this.buttonMODO);
            this.groupBoxConfiguracion.Controls.Add(this.buttonNiñoAdulto);
            this.groupBoxConfiguracion.Location = new System.Drawing.Point(815, 86);
            this.groupBoxConfiguracion.Name = "groupBoxConfiguracion";
            this.groupBoxConfiguracion.Size = new System.Drawing.Size(249, 275);
            this.groupBoxConfiguracion.TabIndex = 32;
            this.groupBoxConfiguracion.TabStop = false;
            this.groupBoxConfiguracion.Text = "Configuración";
            // 
            // buttonConfigurar
            // 
            this.buttonConfigurar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonConfigurar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonConfigurar.Location = new System.Drawing.Point(41, 190);
            this.buttonConfigurar.Name = "buttonConfigurar";
            this.buttonConfigurar.Size = new System.Drawing.Size(172, 72);
            this.buttonConfigurar.TabIndex = 28;
            this.buttonConfigurar.Text = "CONFIGURAR";
            this.buttonConfigurar.UseVisualStyleBackColor = false;
            // 
            // groupBoxHoras
            // 
            this.groupBoxHoras.Controls.Add(this.label12);
            this.groupBoxHoras.Controls.Add(this.label13);
            this.groupBoxHoras.Controls.Add(this.labelhora);
            this.groupBoxHoras.Controls.Add(this.labelFinCiclo);
            this.groupBoxHoras.Controls.Add(this.label10);
            this.groupBoxHoras.Controls.Add(this.label14);
            this.groupBoxHoras.Controls.Add(this.labelHoraInicio);
            this.groupBoxHoras.Controls.Add(this.labelInicioCiclo);
            this.groupBoxHoras.Location = new System.Drawing.Point(814, 367);
            this.groupBoxHoras.Name = "groupBoxHoras";
            this.groupBoxHoras.Size = new System.Drawing.Size(250, 295);
            this.groupBoxHoras.TabIndex = 33;
            this.groupBoxHoras.TabStop = false;
            this.groupBoxHoras.Text = "Horas";
            // 
            // groupBoxPC
            // 
            this.groupBoxPC.Controls.Add(this.label1);
            this.groupBoxPC.Controls.Add(this.label8);
            this.groupBoxPC.Controls.Add(this.label11);
            this.groupBoxPC.Controls.Add(this.labelT);
            this.groupBoxPC.Controls.Add(this.labelCiclo);
            this.groupBoxPC.Controls.Add(this.labelminutes);
            this.groupBoxPC.Location = new System.Drawing.Point(550, 86);
            this.groupBoxPC.Name = "groupBoxPC";
            this.groupBoxPC.Size = new System.Drawing.Size(258, 97);
            this.groupBoxPC.TabIndex = 34;
            this.groupBoxPC.TabStop = false;
            this.groupBoxPC.Text = "Periodos y Ciclos";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(6, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 25);
            this.label1.TabIndex = 19;
            this.label1.Text = "min";
            // 
            // buttonBloqueo
            // 
            this.buttonBloqueo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.buttonBloqueo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBloqueo.Location = new System.Drawing.Point(532, 8);
            this.buttonBloqueo.Name = "buttonBloqueo";
            this.buttonBloqueo.Size = new System.Drawing.Size(527, 72);
            this.buttonBloqueo.TabIndex = 29;
            this.buttonBloqueo.Text = "PANTALLA DESBLOQUEADA";
            this.buttonBloqueo.UseVisualStyleBackColor = false;
            this.buttonBloqueo.Click += new System.EventHandler(this.buttonBloqueo_Click);
            // 
            // timerRefresco
            // 
            this.timerRefresco.Interval = 1000;
            this.timerRefresco.Tick += new System.EventHandler(this.timerRefresco_Tick);
            // 
            // frmTestDigestorSuplente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1028, 674);
            this.Controls.Add(this.buttonBloqueo);
            this.Controls.Add(this.groupBoxPC);
            this.Controls.Add(this.groupBoxHoras);
            this.Controls.Add(this.groupBoxConfiguracion);
            this.Controls.Add(this.groupBoxAcciones);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.groupboxSTARTSTOP);
            this.Controls.Add(this.buttonTrasvaseE_I);
            this.Controls.Add(this.groupBoxIntestino);
            this.Controls.Add(this.groupBoxEstomago);
            this.Name = "frmTestDigestorSuplente";
            this.Text = "DIGESTOR SUPLENTE";
            this.Load += new System.EventHandler(this.frmTestDigestorSuplente_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmTestDigestorSuplente_FormClosed);
            this.groupBoxEstomago.ResumeLayout(false);
            this.groupBoxEstomago.PerformLayout();
            this.groupBoxIntestino.ResumeLayout(false);
            this.groupBoxIntestino.PerformLayout();
            this.groupboxSTARTSTOP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBoxAcciones.ResumeLayout(false);
            this.groupBoxAcciones.PerformLayout();
            this.groupBoxConfiguracion.ResumeLayout(false);
            this.groupBoxHoras.ResumeLayout(false);
            this.groupBoxHoras.PerformLayout();
            this.groupBoxPC.ResumeLayout(false);
            this.groupBoxPC.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ZedGraph.ZedGraphControl zedGraphControlPHE;
        private ZedGraph.ZedGraphControl zedGraphControlPHI;
        private System.Windows.Forms.Timer timerT;
        private System.Windows.Forms.Button buttonSTART;
        private System.Windows.Forms.Button buttonSTOP;
        private System.Windows.Forms.GroupBox groupBoxEstomago;
        private System.Windows.Forms.Label labelPHEref;
        private System.Windows.Forms.GroupBox groupBoxIntestino;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label labelT;
        private System.Windows.Forms.Label labelAcciones;
        private System.Windows.Forms.Button buttonMODO;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label labelCiclo;
        private System.Windows.Forms.Label labelminutes;
        private System.Windows.Forms.Label labelhora;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label labelHoraInicio;
        private System.Windows.Forms.Label labelInicioCiclo;
        private System.Windows.Forms.Label labelFinCiclo;
        private System.Windows.Forms.Button buttonNiñoAdulto;
        private System.Windows.Forms.Label labelPHE;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button buttonBombaHCl;
        private System.Windows.Forms.Button buttonBombaCultivo;
        private System.Windows.Forms.Label labelControlActivoE;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label labelTipoControlE;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button buttonNaOH;
        private System.Windows.Forms.Button buttonPancreatina;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label labelControlActivoI;
        private System.Windows.Forms.Label labelTipoControlI;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label labelPHI;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label labelPHIref;
        private System.Windows.Forms.Button buttonTrasvaseE_I;
        private System.Windows.Forms.GroupBox groupboxSTARTSTOP;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBoxAcciones;
        private System.Windows.Forms.GroupBox groupBoxConfiguracion;
        private System.Windows.Forms.Button buttonConfigurar;
        private System.Windows.Forms.GroupBox groupBoxHoras;
        private System.Windows.Forms.GroupBox groupBoxPC;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonBloqueo;
        private System.Windows.Forms.Timer timerRefresco;
        private System.Windows.Forms.Button buttonPepsina;
    }
}