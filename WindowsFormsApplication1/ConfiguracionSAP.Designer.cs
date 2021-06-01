namespace WindowsFormsApplication1
{
    partial class ConfiguracionSAP
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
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
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnactualizar = new System.Windows.Forms.Button();
            this.lb5 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtmsj = new System.Windows.Forms.TextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.btnEliminar = new System.Windows.Forms.Button();
            this.toolTip3 = new System.Windows.Forms.ToolTip(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.SAP_operacionWeb = new System.Windows.Forms.TextBox();
            this.lb6 = new System.Windows.Forms.Label();
            this.SAP_idBascula = new System.Windows.Forms.TextBox();
            this.SAP_usuarioLogin = new System.Windows.Forms.TextBox();
            this.lb1 = new System.Windows.Forms.Label();
            this.SAP_contraseña = new System.Windows.Forms.TextBox();
            this.lb2 = new System.Windows.Forms.Label();
            this.SAP_usuarioSAP = new System.Windows.Forms.TextBox();
            this.lb3 = new System.Windows.Forms.Label();
            this.SAP_direccionIP = new System.Windows.Forms.TextBox();
            this.lb4 = new System.Windows.Forms.Label();
            this.SAP_centro = new System.Windows.Forms.TextBox();
            this.lb7 = new System.Windows.Forms.Label();
            this.SAP_AppPeticion = new System.Windows.Forms.TextBox();
            this.lb8 = new System.Windows.Forms.Label();
            this.btn_ejemplo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnactualizar
            // 
            this.btnactualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnactualizar.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnactualizar.Location = new System.Drawing.Point(132, 287);
            this.btnactualizar.Name = "btnactualizar";
            this.btnactualizar.Size = new System.Drawing.Size(73, 27);
            this.btnactualizar.TabIndex = 17;
            this.btnactualizar.Text = "GUARDAR";
            this.btnactualizar.UseVisualStyleBackColor = true;
            this.btnactualizar.Click += new System.EventHandler(this.btnactualizar_Click);
            // 
            // lb5
            // 
            this.lb5.AutoSize = true;
            this.lb5.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb5.Location = new System.Drawing.Point(32, 109);
            this.lb5.Name = "lb5";
            this.lb5.Size = new System.Drawing.Size(100, 14);
            this.lb5.TabIndex = 12;
            this.lb5.Text = "OPERACIÓN WEB:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(190, 337);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 13);
            this.label5.TabIndex = 19;
            // 
            // txtmsj
            // 
            this.txtmsj.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtmsj.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtmsj.CausesValidation = false;
            this.txtmsj.Enabled = false;
            this.txtmsj.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmsj.Location = new System.Drawing.Point(29, 323);
            this.txtmsj.Multiline = true;
            this.txtmsj.Name = "txtmsj";
            this.txtmsj.Size = new System.Drawing.Size(422, 88);
            this.txtmsj.TabIndex = 20;
            // 
            // btnEliminar
            // 
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.Location = new System.Drawing.Point(211, 287);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(73, 27);
            this.btnEliminar.TabIndex = 21;
            this.btnEliminar.Text = "ELIMINAR ";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApplication1.Properties.Resources.logo2;
            this.pictureBox1.Location = new System.Drawing.Point(361, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(110, 69);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 22;
            this.pictureBox1.TabStop = false;
            // 
            // SAP_operacionWeb
            // 
            this.SAP_operacionWeb.Location = new System.Drawing.Point(139, 109);
            this.SAP_operacionWeb.Name = "SAP_operacionWeb";
            this.SAP_operacionWeb.Size = new System.Drawing.Size(219, 20);
            this.SAP_operacionWeb.TabIndex = 24;
            // 
            // lb6
            // 
            this.lb6.AutoSize = true;
            this.lb6.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb6.Location = new System.Drawing.Point(58, 161);
            this.lb6.Name = "lb6";
            this.lb6.Size = new System.Drawing.Size(74, 14);
            this.lb6.TabIndex = 25;
            this.lb6.Text = "ID BASCULA:";
            // 
            // SAP_idBascula
            // 
            this.SAP_idBascula.Location = new System.Drawing.Point(139, 161);
            this.SAP_idBascula.MaxLength = 2;
            this.SAP_idBascula.Name = "SAP_idBascula";
            this.SAP_idBascula.Size = new System.Drawing.Size(219, 20);
            this.SAP_idBascula.TabIndex = 26;
            // 
            // SAP_usuarioLogin
            // 
            this.SAP_usuarioLogin.Location = new System.Drawing.Point(139, 213);
            this.SAP_usuarioLogin.Name = "SAP_usuarioLogin";
            this.SAP_usuarioLogin.Size = new System.Drawing.Size(219, 20);
            this.SAP_usuarioLogin.TabIndex = 28;
            // 
            // lb1
            // 
            this.lb1.AutoSize = true;
            this.lb1.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb1.Location = new System.Drawing.Point(37, 213);
            this.lb1.Name = "lb1";
            this.lb1.Size = new System.Drawing.Size(95, 14);
            this.lb1.TabIndex = 27;
            this.lb1.Text = "USUARIO LOGIN:";
            // 
            // SAP_contraseña
            // 
            this.SAP_contraseña.Location = new System.Drawing.Point(139, 239);
            this.SAP_contraseña.Name = "SAP_contraseña";
            this.SAP_contraseña.Size = new System.Drawing.Size(219, 20);
            this.SAP_contraseña.TabIndex = 30;
            // 
            // lb2
            // 
            this.lb2.AutoSize = true;
            this.lb2.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb2.Location = new System.Drawing.Point(48, 239);
            this.lb2.Name = "lb2";
            this.lb2.Size = new System.Drawing.Size(84, 14);
            this.lb2.TabIndex = 29;
            this.lb2.Text = "CONTRASEÑA:";
            // 
            // SAP_usuarioSAP
            // 
            this.SAP_usuarioSAP.Location = new System.Drawing.Point(139, 55);
            this.SAP_usuarioSAP.MaxLength = 10;
            this.SAP_usuarioSAP.Name = "SAP_usuarioSAP";
            this.SAP_usuarioSAP.Size = new System.Drawing.Size(219, 20);
            this.SAP_usuarioSAP.TabIndex = 32;
            // 
            // lb3
            // 
            this.lb3.AutoSize = true;
            this.lb3.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb3.Location = new System.Drawing.Point(50, 55);
            this.lb3.Name = "lb3";
            this.lb3.Size = new System.Drawing.Size(82, 14);
            this.lb3.TabIndex = 31;
            this.lb3.Text = "USUARIO SAP:";
            // 
            // SAP_direccionIP
            // 
            this.SAP_direccionIP.Location = new System.Drawing.Point(139, 83);
            this.SAP_direccionIP.MaxLength = 15;
            this.SAP_direccionIP.Name = "SAP_direccionIP";
            this.SAP_direccionIP.Size = new System.Drawing.Size(219, 20);
            this.SAP_direccionIP.TabIndex = 34;
            // 
            // lb4
            // 
            this.lb4.AutoSize = true;
            this.lb4.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb4.Location = new System.Drawing.Point(28, 83);
            this.lb4.Name = "lb4";
            this.lb4.Size = new System.Drawing.Size(105, 14);
            this.lb4.TabIndex = 33;
            this.lb4.Text = "DIRECCIÓN IP SAP:";
            // 
            // SAP_centro
            // 
            this.SAP_centro.Location = new System.Drawing.Point(139, 187);
            this.SAP_centro.MaxLength = 4;
            this.SAP_centro.Name = "SAP_centro";
            this.SAP_centro.Size = new System.Drawing.Size(219, 20);
            this.SAP_centro.TabIndex = 36;
            // 
            // lb7
            // 
            this.lb7.AutoSize = true;
            this.lb7.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb7.Location = new System.Drawing.Point(79, 187);
            this.lb7.Name = "lb7";
            this.lb7.Size = new System.Drawing.Size(53, 14);
            this.lb7.TabIndex = 35;
            this.lb7.Text = "CENTRO:";
            // 
            // SAP_AppPeticion
            // 
            this.SAP_AppPeticion.Location = new System.Drawing.Point(139, 135);
            this.SAP_AppPeticion.Name = "SAP_AppPeticion";
            this.SAP_AppPeticion.Size = new System.Drawing.Size(219, 20);
            this.SAP_AppPeticion.TabIndex = 38;
            // 
            // lb8
            // 
            this.lb8.AutoSize = true;
            this.lb8.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb8.Location = new System.Drawing.Point(7, 135);
            this.lb8.Name = "lb8";
            this.lb8.Size = new System.Drawing.Size(125, 14);
            this.lb8.TabIndex = 37;
            this.lb8.Text = "APLICATIVO PETICIÓN:";
            // 
            // btn_ejemplo
            // 
            this.btn_ejemplo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ejemplo.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ejemplo.Location = new System.Drawing.Point(290, 287);
            this.btn_ejemplo.Name = "btn_ejemplo";
            this.btn_ejemplo.Size = new System.Drawing.Size(73, 27);
            this.btn_ejemplo.TabIndex = 39;
            this.btn_ejemplo.Text = "EJEMPLO";
            this.btn_ejemplo.UseVisualStyleBackColor = true;
            this.btn_ejemplo.Click += new System.EventHandler(this.btn_ejemplo_Click);
            // 
            // ConfiguracionSAP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(478, 423);
            this.Controls.Add(this.btn_ejemplo);
            this.Controls.Add(this.SAP_AppPeticion);
            this.Controls.Add(this.lb8);
            this.Controls.Add(this.SAP_centro);
            this.Controls.Add(this.lb7);
            this.Controls.Add(this.SAP_direccionIP);
            this.Controls.Add(this.lb4);
            this.Controls.Add(this.SAP_usuarioSAP);
            this.Controls.Add(this.lb3);
            this.Controls.Add(this.SAP_contraseña);
            this.Controls.Add(this.lb2);
            this.Controls.Add(this.SAP_usuarioLogin);
            this.Controls.Add(this.lb1);
            this.Controls.Add(this.SAP_idBascula);
            this.Controls.Add(this.lb6);
            this.Controls.Add(this.SAP_operacionWeb);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.txtmsj);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnactualizar);
            this.Controls.Add(this.lb5);
            this.Name = "ConfiguracionSAP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Parametros SAP";
            this.Load += new System.EventHandler(this.FormAdmin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btnactualizar;
        internal System.Windows.Forms.Label lb5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtmsj;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip toolTip2;
        internal System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.ToolTip toolTip3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox SAP_operacionWeb;
        internal System.Windows.Forms.Label lb6;
        private System.Windows.Forms.TextBox SAP_idBascula;
        private System.Windows.Forms.TextBox SAP_usuarioLogin;
        internal System.Windows.Forms.Label lb1;
        private System.Windows.Forms.TextBox SAP_contraseña;
        internal System.Windows.Forms.Label lb2;
        private System.Windows.Forms.TextBox SAP_usuarioSAP;
        internal System.Windows.Forms.Label lb3;
        private System.Windows.Forms.TextBox SAP_direccionIP;
        internal System.Windows.Forms.Label lb4;
        private System.Windows.Forms.TextBox SAP_centro;
        internal System.Windows.Forms.Label lb7;
        private System.Windows.Forms.TextBox SAP_AppPeticion;
        internal System.Windows.Forms.Label lb8;
        internal System.Windows.Forms.Button btn_ejemplo;
    }
}

