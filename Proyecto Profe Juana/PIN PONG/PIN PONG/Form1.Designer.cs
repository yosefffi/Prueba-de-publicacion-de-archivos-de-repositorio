namespace PIN_PONG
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.vsBarraJugador1 = new System.Windows.Forms.VScrollBar();
            this.vsBarraJugador2 = new System.Windows.Forms.VScrollBar();
            this.txtRaquetaJugador1 = new System.Windows.Forms.TextBox();
            this.txtRaquetaJugador2 = new System.Windows.Forms.TextBox();
            this.lblPuntuacionJugador1 = new System.Windows.Forms.Label();
            this.lblPuntuacionJugador2 = new System.Windows.Forms.Label();
            this.picPelota = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnInicia = new System.Windows.Forms.Button();
            this.lblNivel = new System.Windows.Forms.Label();
            this.txtLimiteAncho = new System.Windows.Forms.Label();
            this.txtLimiteAlto = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picPelota)).BeginInit();
            this.SuspendLayout();
            // 
            // vsBarraJugador1
            // 
            this.vsBarraJugador1.Location = new System.Drawing.Point(58, 70);
            this.vsBarraJugador1.Maximum = 400;
            this.vsBarraJugador1.Name = "vsBarraJugador1";
            this.vsBarraJugador1.Size = new System.Drawing.Size(43, 297);
            this.vsBarraJugador1.TabIndex = 0;
            this.vsBarraJugador1.Scroll += new System.Windows.Forms.ScrollEventHandler(this.vsBarraJugador1_Scroll);
            // 
            // vsBarraJugador2
            // 
            this.vsBarraJugador2.Location = new System.Drawing.Point(691, 70);
            this.vsBarraJugador2.Maximum = 400;
            this.vsBarraJugador2.Name = "vsBarraJugador2";
            this.vsBarraJugador2.Size = new System.Drawing.Size(43, 297);
            this.vsBarraJugador2.TabIndex = 1;
            this.vsBarraJugador2.Scroll += new System.Windows.Forms.ScrollEventHandler(this.vsBarraJugador2_Scroll);
            // 
            // txtRaquetaJugador1
            // 
            this.txtRaquetaJugador1.BackColor = System.Drawing.Color.Blue;
            this.txtRaquetaJugador1.Location = new System.Drawing.Point(170, 70);
            this.txtRaquetaJugador1.Multiline = true;
            this.txtRaquetaJugador1.Name = "txtRaquetaJugador1";
            this.txtRaquetaJugador1.Size = new System.Drawing.Size(16, 59);
            this.txtRaquetaJugador1.TabIndex = 2;
            // 
            // txtRaquetaJugador2
            // 
            this.txtRaquetaJugador2.BackColor = System.Drawing.Color.Red;
            this.txtRaquetaJugador2.Location = new System.Drawing.Point(609, 70);
            this.txtRaquetaJugador2.Multiline = true;
            this.txtRaquetaJugador2.Name = "txtRaquetaJugador2";
            this.txtRaquetaJugador2.Size = new System.Drawing.Size(16, 59);
            this.txtRaquetaJugador2.TabIndex = 3;
            // 
            // lblPuntuacionJugador1
            // 
            this.lblPuntuacionJugador1.BackColor = System.Drawing.Color.Blue;
            this.lblPuntuacionJugador1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntuacionJugador1.Location = new System.Drawing.Point(12, -1);
            this.lblPuntuacionJugador1.Name = "lblPuntuacionJugador1";
            this.lblPuntuacionJugador1.Size = new System.Drawing.Size(304, 23);
            this.lblPuntuacionJugador1.TabIndex = 4;
            this.lblPuntuacionJugador1.Text = "Jugador 1:";
            // 
            // lblPuntuacionJugador2
            // 
            this.lblPuntuacionJugador2.BackColor = System.Drawing.Color.Red;
            this.lblPuntuacionJugador2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntuacionJugador2.Location = new System.Drawing.Point(427, -1);
            this.lblPuntuacionJugador2.Name = "lblPuntuacionJugador2";
            this.lblPuntuacionJugador2.Size = new System.Drawing.Size(361, 23);
            this.lblPuntuacionJugador2.TabIndex = 5;
            this.lblPuntuacionJugador2.Text = "Jugador 2:";
            // 
            // picPelota
            // 
            this.picPelota.Image = ((System.Drawing.Image)(resources.GetObject("picPelota.Image")));
            this.picPelota.Location = new System.Drawing.Point(322, 243);
            this.picPelota.Name = "picPelota";
            this.picPelota.Size = new System.Drawing.Size(75, 75);
            this.picPelota.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picPelota.TabIndex = 6;
            this.picPelota.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnInicia
            // 
            this.btnInicia.Location = new System.Drawing.Point(322, -1);
            this.btnInicia.Name = "btnInicia";
            this.btnInicia.Size = new System.Drawing.Size(75, 23);
            this.btnInicia.TabIndex = 7;
            this.btnInicia.Text = "Inicia";
            this.btnInicia.UseVisualStyleBackColor = true;
            this.btnInicia.Click += new System.EventHandler(this.btnInicia_Click);
            // 
            // lblNivel
            // 
            this.lblNivel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNivel.Location = new System.Drawing.Point(263, 25);
            this.lblNivel.Name = "lblNivel";
            this.lblNivel.Size = new System.Drawing.Size(164, 23);
            this.lblNivel.TabIndex = 8;
            this.lblNivel.Text = "Nivel:";
            // 
            // txtLimiteAncho
            // 
            this.txtLimiteAncho.BackColor = System.Drawing.Color.Blue;
            this.txtLimiteAncho.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLimiteAncho.Location = new System.Drawing.Point(-1, 418);
            this.txtLimiteAncho.Name = "txtLimiteAncho";
            this.txtLimiteAncho.Size = new System.Drawing.Size(802, 23);
            this.txtLimiteAncho.TabIndex = 9;
            this.txtLimiteAncho.Visible = false;
            
            // 
            // txtLimiteAlto
            // 
            this.txtLimiteAlto.BackColor = System.Drawing.Color.Blue;
            this.txtLimiteAlto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLimiteAlto.Location = new System.Drawing.Point(776, -22);
            this.txtLimiteAlto.Name = "txtLimiteAlto";
            this.txtLimiteAlto.Size = new System.Drawing.Size(25, 479);
            this.txtLimiteAlto.TabIndex = 10;
            this.txtLimiteAlto.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtLimiteAlto);
            this.Controls.Add(this.txtLimiteAncho);
            this.Controls.Add(this.lblNivel);
            this.Controls.Add(this.btnInicia);
            this.Controls.Add(this.picPelota);
            this.Controls.Add(this.lblPuntuacionJugador2);
            this.Controls.Add(this.lblPuntuacionJugador1);
            this.Controls.Add(this.txtRaquetaJugador2);
            this.Controls.Add(this.txtRaquetaJugador1);
            this.Controls.Add(this.vsBarraJugador2);
            this.Controls.Add(this.vsBarraJugador1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picPelota)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.VScrollBar vsBarraJugador1;
        private System.Windows.Forms.VScrollBar vsBarraJugador2;
        private System.Windows.Forms.TextBox txtRaquetaJugador1;
        private System.Windows.Forms.TextBox txtRaquetaJugador2;
        private System.Windows.Forms.Label lblPuntuacionJugador1;
        private System.Windows.Forms.Label lblPuntuacionJugador2;
        private System.Windows.Forms.PictureBox picPelota;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnInicia;
        private System.Windows.Forms.Label lblNivel;
        private System.Windows.Forms.Label txtLimiteAncho;
        private System.Windows.Forms.Label txtLimiteAlto;
    }
}

