namespace WindowsFormsApplication1
{
    partial class Bascula_Ppal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Bascula_Ppal));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.backgroundWorker = new System.ComponentModel.BackgroundWorker();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.KgBascula = new System.Windows.Forms.Label();
            this.SpPuertos = new System.IO.Ports.SerialPort(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.configuracionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarAplicaciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.conexionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PingSap = new System.Windows.Forms.ToolStripMenuItem();
            this.iniciarSerialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reiniciarBasculaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.propiedadesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reiniciarContadorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_CerrarApp = new System.Windows.Forms.ToolStripMenuItem();
            this.cargarPesoAutomáticamenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.version10ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abrirManualDeUsoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lbl_EstadosBascula = new System.Windows.Forms.TextBox();
            this.labelEstadosUsuario = new System.Windows.Forms.TextBox();
            this.eventLog1 = new System.Diagnostics.EventLog();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblE0E3 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBoxE2R = new System.Windows.Forms.PictureBox();
            this.pictureBoxE0V = new System.Windows.Forms.PictureBox();
            this.pictureBoxE1G = new System.Windows.Forms.PictureBox();
            this.pictureBoxE2G = new System.Windows.Forms.PictureBox();
            this.pictureBoxE0G = new System.Windows.Forms.PictureBox();
            this.pictureBoxE1A = new System.Windows.Forms.PictureBox();
            this.pictureBoxE0R = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.box_sap_bad = new System.Windows.Forms.PictureBox();
            this.pictureBoxSerialR = new System.Windows.Forms.PictureBox();
            this.pictureBoxSerialV = new System.Windows.Forms.PictureBox();
            this.box_sap_ok = new System.Windows.Forms.PictureBox();
            this.lblPesoAnterior = new System.Windows.Forms.Label();
            this.lblcajas = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.pictureBoxautoV = new System.Windows.Forms.PictureBox();
            this.pictureBoxautoR = new System.Windows.Forms.PictureBox();
            this.label9 = new System.Windows.Forms.Label();
            this.pictureBoxVerde = new System.Windows.Forms.PictureBox();
            this.pictureBoxVerdemanz = new System.Windows.Forms.PictureBox();
            this.pictureBoxAmarilo = new System.Windows.Forms.PictureBox();
            this.pictureBoxNaranja = new System.Windows.Forms.PictureBox();
            this.pictureBoxRojo = new System.Windows.Forms.PictureBox();
            this.txt_numeroOrden = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.eventLog1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE2R)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE0V)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE1G)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE2G)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE0G)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE1A)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE0R)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.box_sap_bad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSerialR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSerialV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.box_sap_ok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxautoV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxautoR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVerde)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVerdemanz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxAmarilo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxNaranja)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRojo)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(289, 860);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "USUARIO/id bascula:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(307, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(211, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "BÁSCULA EMPAQUE";
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(235, 337);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(376, 58);
            this.btnGuardar.TabIndex = 18;
            this.btnGuardar.Text = "CARGAR PESO DE LA CAJA";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.LocationChanged += new System.EventHandler(this.btnGuardar_Click);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // backgroundWorker
            // 
            this.backgroundWorker.WorkerReportsProgress = true;
            this.backgroundWorker.WorkerSupportsCancellation = true;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.Location = new System.Drawing.Point(444, 858);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(127, 18);
            this.lblUsuario.TabIndex = 21;
            this.lblUsuario.Text = "SSAP/id_Báscula:";
            // 
            // KgBascula
            // 
            this.KgBascula.AutoSize = true;
            this.KgBascula.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KgBascula.Location = new System.Drawing.Point(369, 249);
            this.KgBascula.Name = "KgBascula";
            this.KgBascula.Size = new System.Drawing.Size(80, 29);
            this.KgBascula.TabIndex = 22;
            this.KgBascula.Text = "0.0Kg";
            // 
            // SpPuertos
            // 
            this.SpPuertos.ReceivedBytesThreshold = 50;
            this.SpPuertos.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.DatoRecibido);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem,
            this.conexionesToolStripMenuItem,
            this.propiedadesToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(839, 24);
            this.menuStrip1.TabIndex = 23;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configuracionToolStripMenuItem,
            this.cerrarAplicaciónToolStripMenuItem});
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.menuToolStripMenuItem.Text = "Configuración";
            // 
            // configuracionToolStripMenuItem
            // 
            this.configuracionToolStripMenuItem.Name = "configuracionToolStripMenuItem";
            this.configuracionToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.configuracionToolStripMenuItem.Text = "Parametros SAP";
            this.configuracionToolStripMenuItem.Click += new System.EventHandler(this.configuracionToolStripMenuItem_Click);
            // 
            // cerrarAplicaciónToolStripMenuItem
            // 
            this.cerrarAplicaciónToolStripMenuItem.Name = "cerrarAplicaciónToolStripMenuItem";
            this.cerrarAplicaciónToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.cerrarAplicaciónToolStripMenuItem.Text = "Comunicación serial";
            this.cerrarAplicaciónToolStripMenuItem.Click += new System.EventHandler(this.cerrarAplicaciónToolStripMenuItem_Click);
            // 
            // conexionesToolStripMenuItem
            // 
            this.conexionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PingSap,
            this.iniciarSerialToolStripMenuItem,
            this.reiniciarBasculaToolStripMenuItem});
            this.conexionesToolStripMenuItem.Name = "conexionesToolStripMenuItem";
            this.conexionesToolStripMenuItem.Size = new System.Drawing.Size(81, 20);
            this.conexionesToolStripMenuItem.Text = "Conexiones";
            // 
            // PingSap
            // 
            this.PingSap.Name = "PingSap";
            this.PingSap.Size = new System.Drawing.Size(162, 22);
            this.PingSap.Text = "Conexión SAP";
            this.PingSap.Click += new System.EventHandler(this.PingSap_Click);
            // 
            // iniciarSerialToolStripMenuItem
            // 
            this.iniciarSerialToolStripMenuItem.Name = "iniciarSerialToolStripMenuItem";
            this.iniciarSerialToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.iniciarSerialToolStripMenuItem.Text = "Iniciar Báscula";
            this.iniciarSerialToolStripMenuItem.Click += new System.EventHandler(this.IniciarBascula);
            // 
            // reiniciarBasculaToolStripMenuItem
            // 
            this.reiniciarBasculaToolStripMenuItem.Name = "reiniciarBasculaToolStripMenuItem";
            this.reiniciarBasculaToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.reiniciarBasculaToolStripMenuItem.Text = "Reiniciar Báscula";
            this.reiniciarBasculaToolStripMenuItem.Click += new System.EventHandler(this.reiniciarBascula);
            // 
            // propiedadesToolStripMenuItem
            // 
            this.propiedadesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reiniciarContadorToolStripMenuItem,
            this.btn_CerrarApp,
            this.cargarPesoAutomáticamenteToolStripMenuItem});
            this.propiedadesToolStripMenuItem.Name = "propiedadesToolStripMenuItem";
            this.propiedadesToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.propiedadesToolStripMenuItem.Text = "Opciones";
            // 
            // reiniciarContadorToolStripMenuItem
            // 
            this.reiniciarContadorToolStripMenuItem.Name = "reiniciarContadorToolStripMenuItem";
            this.reiniciarContadorToolStripMenuItem.Size = new System.Drawing.Size(234, 22);
            this.reiniciarContadorToolStripMenuItem.Text = "Reiniciar contador";
            this.reiniciarContadorToolStripMenuItem.Click += new System.EventHandler(this.reiniciarContadorToolStripMenuItem_Click);
            // 
            // btn_CerrarApp
            // 
            this.btn_CerrarApp.Name = "btn_CerrarApp";
            this.btn_CerrarApp.Size = new System.Drawing.Size(234, 22);
            this.btn_CerrarApp.Text = "Cerrar aplicación";
            this.btn_CerrarApp.Click += new System.EventHandler(this.btn_cerrarApp_Click);
            // 
            // cargarPesoAutomáticamenteToolStripMenuItem
            // 
            this.cargarPesoAutomáticamenteToolStripMenuItem.Enabled = false;
            this.cargarPesoAutomáticamenteToolStripMenuItem.Name = "cargarPesoAutomáticamenteToolStripMenuItem";
            this.cargarPesoAutomáticamenteToolStripMenuItem.Size = new System.Drawing.Size(234, 22);
            this.cargarPesoAutomáticamenteToolStripMenuItem.Text = "Cargar peso automáticamente";
            this.cargarPesoAutomáticamenteToolStripMenuItem.Click += new System.EventHandler(this.cargarPesoAutomáticamenteToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.version10ToolStripMenuItem,
            this.abrirManualDeUsoToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.helpToolStripMenuItem.Text = "Ayuda";
            // 
            // version10ToolStripMenuItem
            // 
            this.version10ToolStripMenuItem.Name = "version10ToolStripMenuItem";
            this.version10ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.version10ToolStripMenuItem.Text = "Version Dev 4.0";
            // 
            // abrirManualDeUsoToolStripMenuItem
            // 
            this.abrirManualDeUsoToolStripMenuItem.Name = "abrirManualDeUsoToolStripMenuItem";
            this.abrirManualDeUsoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.abrirManualDeUsoToolStripMenuItem.Text = "Manual de usuario";
            this.abrirManualDeUsoToolStripMenuItem.Click += new System.EventHandler(this.abrirManualDeUsoToolStripMenuItem_Click);
            // 
            // lbl_EstadosBascula
            // 
            this.lbl_EstadosBascula.BackColor = System.Drawing.SystemColors.HighlightText;
            this.lbl_EstadosBascula.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbl_EstadosBascula.Enabled = false;
            this.lbl_EstadosBascula.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EstadosBascula.Location = new System.Drawing.Point(155, 617);
            this.lbl_EstadosBascula.Multiline = true;
            this.lbl_EstadosBascula.Name = "lbl_EstadosBascula";
            this.lbl_EstadosBascula.Size = new System.Drawing.Size(513, 44);
            this.lbl_EstadosBascula.TabIndex = 32;
            this.lbl_EstadosBascula.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelEstadosUsuario
            // 
            this.labelEstadosUsuario.BackColor = System.Drawing.SystemColors.HighlightText;
            this.labelEstadosUsuario.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.labelEstadosUsuario.Enabled = false;
            this.labelEstadosUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEstadosUsuario.Location = new System.Drawing.Point(155, 667);
            this.labelEstadosUsuario.Multiline = true;
            this.labelEstadosUsuario.Name = "labelEstadosUsuario";
            this.labelEstadosUsuario.Size = new System.Drawing.Size(513, 89);
            this.labelEstadosUsuario.TabIndex = 33;
            this.labelEstadosUsuario.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // eventLog1
            // 
            this.eventLog1.SynchronizingObject = this;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(599, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 16);
            this.label5.TabIndex = 54;
            this.label5.Text = "E2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(401, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 16);
            this.label4.TabIndex = 53;
            this.label4.Text = "E1";
            // 
            // lblE0E3
            // 
            this.lblE0E3.AutoSize = true;
            this.lblE0E3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblE0E3.Location = new System.Drawing.Point(178, 120);
            this.lblE0E3.Name = "lblE0E3";
            this.lblE0E3.Size = new System.Drawing.Size(57, 16);
            this.lblE0E3.TabIndex = 52;
            this.lblE0E3.Text = "E0 - E3";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(288, 792);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 59;
            this.label3.Text = "SAP";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(320, 792);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 13);
            this.label6.TabIndex = 60;
            this.label6.Text = "Báscula";
            // 
            // pictureBoxE2R
            // 
            this.pictureBoxE2R.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBoxE2R.Image = global::WindowsFormsApplication1.Properties.Resources.E0_E3;
            this.pictureBoxE2R.Location = new System.Drawing.Point(535, 136);
            this.pictureBoxE2R.Name = "pictureBoxE2R";
            this.pictureBoxE2R.Size = new System.Drawing.Size(146, 75);
            this.pictureBoxE2R.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxE2R.TabIndex = 51;
            this.pictureBoxE2R.TabStop = false;
            this.pictureBoxE2R.Visible = false;
            // 
            // pictureBoxE0V
            // 
            this.pictureBoxE0V.Image = global::WindowsFormsApplication1.Properties.Resources.E1;
            this.pictureBoxE0V.Location = new System.Drawing.Point(125, 136);
            this.pictureBoxE0V.Name = "pictureBoxE0V";
            this.pictureBoxE0V.Size = new System.Drawing.Size(154, 75);
            this.pictureBoxE0V.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxE0V.TabIndex = 50;
            this.pictureBoxE0V.TabStop = false;
            this.pictureBoxE0V.Visible = false;
            // 
            // pictureBoxE1G
            // 
            this.pictureBoxE1G.Image = global::WindowsFormsApplication1.Properties.Resources.E1_ENABLED;
            this.pictureBoxE1G.Location = new System.Drawing.Point(334, 136);
            this.pictureBoxE1G.Name = "pictureBoxE1G";
            this.pictureBoxE1G.Size = new System.Drawing.Size(154, 75);
            this.pictureBoxE1G.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxE1G.TabIndex = 49;
            this.pictureBoxE1G.TabStop = false;
            // 
            // pictureBoxE2G
            // 
            this.pictureBoxE2G.Image = global::WindowsFormsApplication1.Properties.Resources.E1_ENABLED;
            this.pictureBoxE2G.Location = new System.Drawing.Point(535, 136);
            this.pictureBoxE2G.Name = "pictureBoxE2G";
            this.pictureBoxE2G.Size = new System.Drawing.Size(146, 75);
            this.pictureBoxE2G.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxE2G.TabIndex = 48;
            this.pictureBoxE2G.TabStop = false;
            // 
            // pictureBoxE0G
            // 
            this.pictureBoxE0G.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBoxE0G.Image = global::WindowsFormsApplication1.Properties.Resources.E0_E3_ENABLED;
            this.pictureBoxE0G.Location = new System.Drawing.Point(127, 136);
            this.pictureBoxE0G.Name = "pictureBoxE0G";
            this.pictureBoxE0G.Size = new System.Drawing.Size(153, 75);
            this.pictureBoxE0G.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxE0G.TabIndex = 47;
            this.pictureBoxE0G.TabStop = false;
            // 
            // pictureBoxE1A
            // 
            this.pictureBoxE1A.Image = global::WindowsFormsApplication1.Properties.Resources.E3;
            this.pictureBoxE1A.Location = new System.Drawing.Point(334, 136);
            this.pictureBoxE1A.Name = "pictureBoxE1A";
            this.pictureBoxE1A.Size = new System.Drawing.Size(154, 75);
            this.pictureBoxE1A.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxE1A.TabIndex = 46;
            this.pictureBoxE1A.TabStop = false;
            this.pictureBoxE1A.Visible = false;
            // 
            // pictureBoxE0R
            // 
            this.pictureBoxE0R.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBoxE0R.Image = global::WindowsFormsApplication1.Properties.Resources.E0_E3;
            this.pictureBoxE0R.Location = new System.Drawing.Point(126, 136);
            this.pictureBoxE0R.Name = "pictureBoxE0R";
            this.pictureBoxE0R.Size = new System.Drawing.Size(153, 75);
            this.pictureBoxE0R.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxE0R.TabIndex = 45;
            this.pictureBoxE0R.TabStop = false;
            this.pictureBoxE0R.Visible = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.ErrorImage")));
            this.pictureBox1.Location = new System.Drawing.Point(634, -21);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(180, 99);
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
            // 
            // box_sap_bad
            // 
            this.box_sap_bad.BackColor = System.Drawing.Color.Red;
            this.box_sap_bad.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.box_sap_bad.Location = new System.Drawing.Point(288, 806);
            this.box_sap_bad.Name = "box_sap_bad";
            this.box_sap_bad.Size = new System.Drawing.Size(28, 33);
            this.box_sap_bad.TabIndex = 61;
            this.box_sap_bad.TabStop = false;
            // 
            // pictureBoxSerialR
            // 
            this.pictureBoxSerialR.BackColor = System.Drawing.Color.Red;
            this.pictureBoxSerialR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxSerialR.Location = new System.Drawing.Point(340, 806);
            this.pictureBoxSerialR.Name = "pictureBoxSerialR";
            this.pictureBoxSerialR.Size = new System.Drawing.Size(28, 33);
            this.pictureBoxSerialR.TabIndex = 62;
            this.pictureBoxSerialR.TabStop = false;
            // 
            // pictureBoxSerialV
            // 
            this.pictureBoxSerialV.BackColor = System.Drawing.Color.Lime;
            this.pictureBoxSerialV.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxSerialV.Location = new System.Drawing.Point(340, 806);
            this.pictureBoxSerialV.Name = "pictureBoxSerialV";
            this.pictureBoxSerialV.Size = new System.Drawing.Size(28, 33);
            this.pictureBoxSerialV.TabIndex = 64;
            this.pictureBoxSerialV.TabStop = false;
            this.pictureBoxSerialV.Visible = false;
            // 
            // box_sap_ok
            // 
            this.box_sap_ok.BackColor = System.Drawing.Color.Lime;
            this.box_sap_ok.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.box_sap_ok.Location = new System.Drawing.Point(289, 805);
            this.box_sap_ok.Name = "box_sap_ok";
            this.box_sap_ok.Size = new System.Drawing.Size(28, 33);
            this.box_sap_ok.TabIndex = 63;
            this.box_sap_ok.TabStop = false;
            this.box_sap_ok.Visible = false;
            // 
            // lblPesoAnterior
            // 
            this.lblPesoAnterior.AutoSize = true;
            this.lblPesoAnterior.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPesoAnterior.Location = new System.Drawing.Point(369, 288);
            this.lblPesoAnterior.Name = "lblPesoAnterior";
            this.lblPesoAnterior.Size = new System.Drawing.Size(80, 29);
            this.lblPesoAnterior.TabIndex = 65;
            this.lblPesoAnterior.Text = "0.0Kg";
            // 
            // lblcajas
            // 
            this.lblcajas.AutoSize = true;
            this.lblcajas.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcajas.Location = new System.Drawing.Point(454, 806);
            this.lblcajas.Name = "lblcajas";
            this.lblcajas.Size = new System.Drawing.Size(32, 33);
            this.lblcajas.TabIndex = 66;
            this.lblcajas.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(439, 792);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 13);
            this.label7.TabIndex = 67;
            this.label7.Text = "Contador";
            // 
            // pictureBoxautoV
            // 
            this.pictureBoxautoV.BackColor = System.Drawing.Color.Lime;
            this.pictureBoxautoV.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxautoV.Location = new System.Drawing.Point(394, 806);
            this.pictureBoxautoV.Name = "pictureBoxautoV";
            this.pictureBoxautoV.Size = new System.Drawing.Size(28, 33);
            this.pictureBoxautoV.TabIndex = 69;
            this.pictureBoxautoV.TabStop = false;
            this.pictureBoxautoV.Visible = false;
            // 
            // pictureBoxautoR
            // 
            this.pictureBoxautoR.BackColor = System.Drawing.Color.Red;
            this.pictureBoxautoR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxautoR.Location = new System.Drawing.Point(394, 806);
            this.pictureBoxautoR.Name = "pictureBoxautoR";
            this.pictureBoxautoR.Size = new System.Drawing.Size(28, 33);
            this.pictureBoxautoR.TabIndex = 68;
            this.pictureBoxautoR.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(371, 792);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(70, 13);
            this.label9.TabIndex = 73;
            this.label9.Text = "Automático";
            // 
            // pictureBoxVerde
            // 
            this.pictureBoxVerde.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.pictureBoxVerde.Location = new System.Drawing.Point(564, 776);
            this.pictureBoxVerde.Name = "pictureBoxVerde";
            this.pictureBoxVerde.Size = new System.Drawing.Size(10, 58);
            this.pictureBoxVerde.TabIndex = 74;
            this.pictureBoxVerde.TabStop = false;
            this.pictureBoxVerde.Visible = false;
            // 
            // pictureBoxVerdemanz
            // 
            this.pictureBoxVerdemanz.BackColor = System.Drawing.Color.Lime;
            this.pictureBoxVerdemanz.Location = new System.Drawing.Point(548, 786);
            this.pictureBoxVerdemanz.Name = "pictureBoxVerdemanz";
            this.pictureBoxVerdemanz.Size = new System.Drawing.Size(10, 48);
            this.pictureBoxVerdemanz.TabIndex = 75;
            this.pictureBoxVerdemanz.TabStop = false;
            this.pictureBoxVerdemanz.Visible = false;
            // 
            // pictureBoxAmarilo
            // 
            this.pictureBoxAmarilo.BackColor = System.Drawing.Color.Yellow;
            this.pictureBoxAmarilo.Location = new System.Drawing.Point(532, 795);
            this.pictureBoxAmarilo.Name = "pictureBoxAmarilo";
            this.pictureBoxAmarilo.Size = new System.Drawing.Size(10, 39);
            this.pictureBoxAmarilo.TabIndex = 76;
            this.pictureBoxAmarilo.TabStop = false;
            this.pictureBoxAmarilo.Visible = false;
            // 
            // pictureBoxNaranja
            // 
            this.pictureBoxNaranja.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pictureBoxNaranja.Location = new System.Drawing.Point(516, 803);
            this.pictureBoxNaranja.Name = "pictureBoxNaranja";
            this.pictureBoxNaranja.Size = new System.Drawing.Size(10, 31);
            this.pictureBoxNaranja.TabIndex = 77;
            this.pictureBoxNaranja.TabStop = false;
            this.pictureBoxNaranja.Visible = false;
            // 
            // pictureBoxRojo
            // 
            this.pictureBoxRojo.BackColor = System.Drawing.Color.Red;
            this.pictureBoxRojo.Location = new System.Drawing.Point(500, 814);
            this.pictureBoxRojo.Name = "pictureBoxRojo";
            this.pictureBoxRojo.Size = new System.Drawing.Size(10, 22);
            this.pictureBoxRojo.TabIndex = 78;
            this.pictureBoxRojo.TabStop = false;
            this.pictureBoxRojo.Visible = false;
            // 
            // txt_numeroOrden
            // 
            this.txt_numeroOrden.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_numeroOrden.Location = new System.Drawing.Point(237, 468);
            this.txt_numeroOrden.MaxLength = 9;
            this.txt_numeroOrden.Name = "txt_numeroOrden";
            this.txt_numeroOrden.Size = new System.Drawing.Size(376, 29);
            this.txt_numeroOrden.TabIndex = 87;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(345, 442);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(165, 24);
            this.label8.TabIndex = 86;
            this.label8.Text = "Número de Orden";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(237, 508);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(376, 58);
            this.button1.TabIndex = 85;
            this.button1.Text = "CARGAR PESO DE REFERENCIA";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.GuardarPesoReferencia);
            // 
            // Bascula_Ppal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(839, 896);
            this.ControlBox = false;
            this.Controls.Add(this.txt_numeroOrden);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pictureBoxRojo);
            this.Controls.Add(this.pictureBoxNaranja);
            this.Controls.Add(this.pictureBoxAmarilo);
            this.Controls.Add(this.pictureBoxVerdemanz);
            this.Controls.Add(this.pictureBoxVerde);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.pictureBoxautoV);
            this.Controls.Add(this.pictureBoxautoR);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblcajas);
            this.Controls.Add(this.lblPesoAnterior);
            this.Controls.Add(this.pictureBoxSerialV);
            this.Controls.Add(this.box_sap_ok);
            this.Controls.Add(this.pictureBoxSerialR);
            this.Controls.Add(this.box_sap_bad);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblE0E3);
            this.Controls.Add(this.pictureBoxE2R);
            this.Controls.Add(this.pictureBoxE0V);
            this.Controls.Add(this.pictureBoxE1G);
            this.Controls.Add(this.pictureBoxE2G);
            this.Controls.Add(this.pictureBoxE0G);
            this.Controls.Add(this.pictureBoxE1A);
            this.Controls.Add(this.pictureBoxE0R);
            this.Controls.Add(this.labelEstadosUsuario);
            this.Controls.Add(this.lbl_EstadosBascula);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.KgBascula);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Bascula_Ppal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lector de Báscula";
            this.Load += new System.EventHandler(this.FormFtp_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.eventLog1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE2R)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE0V)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE1G)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE2G)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE0G)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE1A)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxE0R)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.box_sap_bad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSerialR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSerialV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.box_sap_ok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxautoV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxautoR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVerde)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVerdemanz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxAmarilo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxNaranja)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRojo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGuardar;
        private System.ComponentModel.BackgroundWorker backgroundWorker;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label KgBascula;
        private System.IO.Ports.SerialPort SpPuertos;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem configuracionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cerrarAplicaciónToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem version10ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem propiedadesToolStripMenuItem;
        private System.Windows.Forms.TextBox lbl_EstadosBascula;
        private System.Windows.Forms.TextBox labelEstadosUsuario;
        private System.Diagnostics.EventLog eventLog1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblE0E3;
        private System.Windows.Forms.PictureBox pictureBoxE2R;
        private System.Windows.Forms.PictureBox pictureBoxE0V;
        private System.Windows.Forms.PictureBox pictureBoxE1G;
        private System.Windows.Forms.PictureBox pictureBoxE2G;
        private System.Windows.Forms.PictureBox pictureBoxE0G;
        private System.Windows.Forms.PictureBox pictureBoxE1A;
        private System.Windows.Forms.PictureBox pictureBoxE0R;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBoxSerialV;
        private System.Windows.Forms.PictureBox box_sap_ok;
        private System.Windows.Forms.PictureBox pictureBoxSerialR;
        private System.Windows.Forms.PictureBox box_sap_bad;
        private System.Windows.Forms.Label lblPesoAnterior;
        private System.Windows.Forms.ToolStripMenuItem btn_CerrarApp;
        private System.Windows.Forms.Label lblcajas;
        private System.Windows.Forms.ToolStripMenuItem reiniciarContadorToolStripMenuItem;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.PictureBox pictureBoxautoV;
        private System.Windows.Forms.PictureBox pictureBoxautoR;
        private System.Windows.Forms.ToolStripMenuItem cargarPesoAutomáticamenteToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBoxRojo;
        private System.Windows.Forms.PictureBox pictureBoxNaranja;
        private System.Windows.Forms.PictureBox pictureBoxAmarilo;
        private System.Windows.Forms.PictureBox pictureBoxVerdemanz;
        private System.Windows.Forms.PictureBox pictureBoxVerde;
        private System.Windows.Forms.ToolStripMenuItem abrirManualDeUsoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem conexionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem PingSap;
        private System.Windows.Forms.ToolStripMenuItem iniciarSerialToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reiniciarBasculaToolStripMenuItem;
        private System.Windows.Forms.TextBox txt_numeroOrden;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button1;
    }
}