namespace miniproyectos
{
    partial class parqueadero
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
            this.label1 = new System.Windows.Forms.Label();
            this.TextBoxModelo = new System.Windows.Forms.TextBox();
            this.BotonAgregarAuto = new System.Windows.Forms.Button();
            this.ListBoxNivel1 = new System.Windows.Forms.ListBox();
            this.ListBoxNivel2 = new System.Windows.Forms.ListBox();
            this.ListBoxNivel3 = new System.Windows.Forms.ListBox();
            this.ListBoxNivel4 = new System.Windows.Forms.ListBox();
            this.LabelNivel1 = new System.Windows.Forms.Label();
            this.LabelNivel2 = new System.Windows.Forms.Label();
            this.LabelNivel3 = new System.Windows.Forms.Label();
            this.LabelNivel4 = new System.Windows.Forms.Label();
            this.LabelModelo = new System.Windows.Forms.Label();
            this.LabelNumPlaca = new System.Windows.Forms.Label();
            this.LabelColor = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.TextBoxColor = new System.Windows.Forms.TextBox();
            this.BotonSalir1 = new System.Windows.Forms.Button();
            this.BotonClose = new System.Windows.Forms.Button();
            this.listBoxRegistros = new System.Windows.Forms.ListBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.buttonreporte = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Automovil";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // TextBoxModelo
            // 
            this.TextBoxModelo.Location = new System.Drawing.Point(74, 70);
            this.TextBoxModelo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TextBoxModelo.Name = "TextBoxModelo";
            this.TextBoxModelo.Size = new System.Drawing.Size(132, 22);
            this.TextBoxModelo.TabIndex = 1;
            this.TextBoxModelo.TextChanged += new System.EventHandler(this.TextBoxModelo_TextChanged);
            // 
            // BotonAgregarAuto
            // 
            this.BotonAgregarAuto.Location = new System.Drawing.Point(41, 188);
            this.BotonAgregarAuto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BotonAgregarAuto.Name = "BotonAgregarAuto";
            this.BotonAgregarAuto.Size = new System.Drawing.Size(100, 28);
            this.BotonAgregarAuto.TabIndex = 2;
            this.BotonAgregarAuto.Text = "Agregar";
            this.BotonAgregarAuto.UseVisualStyleBackColor = true;
            this.BotonAgregarAuto.Click += new System.EventHandler(this.BotonAgregarAuto_Click);
            // 
            // ListBoxNivel1
            // 
            this.ListBoxNivel1.FormattingEnabled = true;
            this.ListBoxNivel1.ItemHeight = 16;
            this.ListBoxNivel1.Location = new System.Drawing.Point(613, 61);
            this.ListBoxNivel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ListBoxNivel1.Name = "ListBoxNivel1";
            this.ListBoxNivel1.Size = new System.Drawing.Size(303, 116);
            this.ListBoxNivel1.TabIndex = 3;
            this.ListBoxNivel1.SelectedIndexChanged += new System.EventHandler(this.ListBoxNivel1_SelectedIndexChanged);
            // 
            // ListBoxNivel2
            // 
            this.ListBoxNivel2.FormattingEnabled = true;
            this.ListBoxNivel2.ItemHeight = 16;
            this.ListBoxNivel2.Location = new System.Drawing.Point(1019, 61);
            this.ListBoxNivel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ListBoxNivel2.Name = "ListBoxNivel2";
            this.ListBoxNivel2.Size = new System.Drawing.Size(303, 116);
            this.ListBoxNivel2.TabIndex = 4;
            this.ListBoxNivel2.SelectedIndexChanged += new System.EventHandler(this.ListBoxNivel2_SelectedIndexChanged);
            // 
            // ListBoxNivel3
            // 
            this.ListBoxNivel3.FormattingEnabled = true;
            this.ListBoxNivel3.ItemHeight = 16;
            this.ListBoxNivel3.Location = new System.Drawing.Point(613, 395);
            this.ListBoxNivel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ListBoxNivel3.Name = "ListBoxNivel3";
            this.ListBoxNivel3.Size = new System.Drawing.Size(303, 116);
            this.ListBoxNivel3.TabIndex = 5;
            this.ListBoxNivel3.SelectedIndexChanged += new System.EventHandler(this.ListBoxNivel3_SelectedIndexChanged);
            // 
            // ListBoxNivel4
            // 
            this.ListBoxNivel4.FormattingEnabled = true;
            this.ListBoxNivel4.ItemHeight = 16;
            this.ListBoxNivel4.Location = new System.Drawing.Point(1019, 395);
            this.ListBoxNivel4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ListBoxNivel4.Name = "ListBoxNivel4";
            this.ListBoxNivel4.Size = new System.Drawing.Size(303, 116);
            this.ListBoxNivel4.TabIndex = 6;
            this.ListBoxNivel4.SelectedIndexChanged += new System.EventHandler(this.ListBoxNivel4_SelectedIndexChanged);
            // 
            // LabelNivel1
            // 
            this.LabelNivel1.AutoSize = true;
            this.LabelNivel1.Location = new System.Drawing.Point(726, 41);
            this.LabelNivel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelNivel1.Name = "LabelNivel1";
            this.LabelNivel1.Size = new System.Drawing.Size(45, 16);
            this.LabelNivel1.TabIndex = 7;
            this.LabelNivel1.Text = "Nivel1";
            this.LabelNivel1.Click += new System.EventHandler(this.LabelNivel1_Click);
            // 
            // LabelNivel2
            // 
            this.LabelNivel2.AutoSize = true;
            this.LabelNivel2.Location = new System.Drawing.Point(1145, 41);
            this.LabelNivel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelNivel2.Name = "LabelNivel2";
            this.LabelNivel2.Size = new System.Drawing.Size(45, 16);
            this.LabelNivel2.TabIndex = 8;
            this.LabelNivel2.Text = "Nivel2";
            this.LabelNivel2.Click += new System.EventHandler(this.LabelNivel2_Click);
            // 
            // LabelNivel3
            // 
            this.LabelNivel3.AutoSize = true;
            this.LabelNivel3.Location = new System.Drawing.Point(726, 375);
            this.LabelNivel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelNivel3.Name = "LabelNivel3";
            this.LabelNivel3.Size = new System.Drawing.Size(45, 16);
            this.LabelNivel3.TabIndex = 9;
            this.LabelNivel3.Text = "Nivel3";
            this.LabelNivel3.Click += new System.EventHandler(this.LabelNivel3_Click);
            // 
            // LabelNivel4
            // 
            this.LabelNivel4.AutoSize = true;
            this.LabelNivel4.Location = new System.Drawing.Point(1145, 375);
            this.LabelNivel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelNivel4.Name = "LabelNivel4";
            this.LabelNivel4.Size = new System.Drawing.Size(45, 16);
            this.LabelNivel4.TabIndex = 10;
            this.LabelNivel4.Text = "Nivel4";
            this.LabelNivel4.Click += new System.EventHandler(this.LabelNivel4_Click);
            // 
            // LabelModelo
            // 
            this.LabelModelo.AutoSize = true;
            this.LabelModelo.Location = new System.Drawing.Point(13, 73);
            this.LabelModelo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelModelo.Name = "LabelModelo";
            this.LabelModelo.Size = new System.Drawing.Size(56, 16);
            this.LabelModelo.TabIndex = 11;
            this.LabelModelo.Text = "Modelo:";
            this.LabelModelo.Click += new System.EventHandler(this.LabelModelo_Click);
            // 
            // LabelNumPlaca
            // 
            this.LabelNumPlaca.AutoSize = true;
            this.LabelNumPlaca.Location = new System.Drawing.Point(13, 110);
            this.LabelNumPlaca.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelNumPlaca.Name = "LabelNumPlaca";
            this.LabelNumPlaca.Size = new System.Drawing.Size(73, 16);
            this.LabelNumPlaca.TabIndex = 12;
            this.LabelNumPlaca.Text = "NumPlaca:";
            this.LabelNumPlaca.Click += new System.EventHandler(this.LabelNumPlaca_Click);
            // 
            // LabelColor
            // 
            this.LabelColor.AutoSize = true;
            this.LabelColor.Location = new System.Drawing.Point(13, 146);
            this.LabelColor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelColor.Name = "LabelColor";
            this.LabelColor.Size = new System.Drawing.Size(42, 16);
            this.LabelColor.TabIndex = 13;
            this.LabelColor.Text = "Color:";
            this.LabelColor.Click += new System.EventHandler(this.LabelColor_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(91, 107);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(132, 22);
            this.textBox1.TabIndex = 14;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // TextBoxColor
            // 
            this.TextBoxColor.Location = new System.Drawing.Point(60, 143);
            this.TextBoxColor.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TextBoxColor.Name = "TextBoxColor";
            this.TextBoxColor.Size = new System.Drawing.Size(132, 22);
            this.TextBoxColor.TabIndex = 15;
            this.TextBoxColor.TextChanged += new System.EventHandler(this.TextBoxColor_TextChanged);
            // 
            // BotonSalir1
            // 
            this.BotonSalir1.Location = new System.Drawing.Point(41, 243);
            this.BotonSalir1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BotonSalir1.Name = "BotonSalir1";
            this.BotonSalir1.Size = new System.Drawing.Size(100, 28);
            this.BotonSalir1.TabIndex = 16;
            this.BotonSalir1.Text = "Sacar";
            this.BotonSalir1.UseVisualStyleBackColor = true;
            this.BotonSalir1.Click += new System.EventHandler(this.BotonSalir1_Click);
            // 
            // BotonClose
            // 
            this.BotonClose.Location = new System.Drawing.Point(1267, 650);
            this.BotonClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BotonClose.Name = "BotonClose";
            this.BotonClose.Size = new System.Drawing.Size(100, 28);
            this.BotonClose.TabIndex = 20;
            this.BotonClose.Text = "Salir";
            this.BotonClose.UseVisualStyleBackColor = true;
            this.BotonClose.Click += new System.EventHandler(this.BotonClose_Click);
            // 
            // listBoxRegistros
            // 
            this.listBoxRegistros.FormattingEnabled = true;
            this.listBoxRegistros.ItemHeight = 16;
            this.listBoxRegistros.Location = new System.Drawing.Point(16, 308);
            this.listBoxRegistros.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxRegistros.Name = "listBoxRegistros";
            this.listBoxRegistros.Size = new System.Drawing.Size(373, 372);
            this.listBoxRegistros.TabIndex = 21;
            this.listBoxRegistros.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(682, 194);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(132, 22);
            this.textBox2.TabIndex = 22;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(1112, 185);
            this.textBox3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(132, 22);
            this.textBox3.TabIndex = 23;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(692, 536);
            this.textBox4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(132, 22);
            this.textBox4.TabIndex = 24;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(1112, 519);
            this.textBox5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(132, 22);
            this.textBox5.TabIndex = 25;
            // 
            // buttonreporte
            // 
            this.buttonreporte.Location = new System.Drawing.Point(1159, 630);
            this.buttonreporte.Margin = new System.Windows.Forms.Padding(4);
            this.buttonreporte.Name = "buttonreporte";
            this.buttonreporte.Size = new System.Drawing.Size(100, 48);
            this.buttonreporte.TabIndex = 26;
            this.buttonreporte.Text = "Reporte de ingresos";
            this.buttonreporte.UseVisualStyleBackColor = true;
            this.buttonreporte.Click += new System.EventHandler(this.buttonreporte_Click);
            // 
            // parqueadero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1383, 693);
            this.Controls.Add(this.buttonreporte);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.listBoxRegistros);
            this.Controls.Add(this.BotonClose);
            this.Controls.Add(this.BotonSalir1);
            this.Controls.Add(this.TextBoxColor);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.LabelColor);
            this.Controls.Add(this.LabelNumPlaca);
            this.Controls.Add(this.LabelModelo);
            this.Controls.Add(this.LabelNivel4);
            this.Controls.Add(this.LabelNivel3);
            this.Controls.Add(this.LabelNivel2);
            this.Controls.Add(this.LabelNivel1);
            this.Controls.Add(this.ListBoxNivel4);
            this.Controls.Add(this.ListBoxNivel3);
            this.Controls.Add(this.ListBoxNivel2);
            this.Controls.Add(this.ListBoxNivel1);
            this.Controls.Add(this.BotonAgregarAuto);
            this.Controls.Add(this.TextBoxModelo);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "parqueadero";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TextBoxModelo;
        private System.Windows.Forms.Button BotonAgregarAuto;
        private System.Windows.Forms.ListBox ListBoxNivel1;
        private System.Windows.Forms.ListBox ListBoxNivel2;
        private System.Windows.Forms.ListBox ListBoxNivel3;
        private System.Windows.Forms.ListBox ListBoxNivel4;
        private System.Windows.Forms.Label LabelNivel1;
        private System.Windows.Forms.Label LabelNivel2;
        private System.Windows.Forms.Label LabelNivel3;
        private System.Windows.Forms.Label LabelNivel4;
        private System.Windows.Forms.Label LabelModelo;
        private System.Windows.Forms.Label LabelNumPlaca;
        private System.Windows.Forms.Label LabelColor;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox TextBoxColor;
        private System.Windows.Forms.Button BotonSalir1;
        private System.Windows.Forms.Button BotonClose;
        private System.Windows.Forms.ListBox listBoxRegistros;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Button buttonreporte;
    }
}

