namespace La_Toscana_pizzeria
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            label2 = new Label();
            label1 = new Label();
            grbCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            label5 = new Label();
            txtTelefono = new TextBox();
            txtNombreCompleto = new TextBox();
            label4 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            rdbFamiliar = new RadioButton();
            rdbMediana = new RadioButton();
            rdbPersonal = new RadioButton();
            groupBox2 = new GroupBox();
            chkVegetales = new CheckBox();
            chkPepperoni = new CheckBox();
            chkQuesoExtra = new CheckBox();
            groupBox3 = new GroupBox();
            rdbEnElLocal = new RadioButton();
            rdbADomicilio = new RadioButton();
            rdbParaLlevar = new RadioButton();
            pnlResumen = new Panel();
            lblTotal = new Label();
            label9 = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            pnlBotones = new Panel();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            pnlEncabezado.SuspendLayout();
            grbCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Brown;
            pnlEncabezado.Controls.Add(label2);
            pnlEncabezado.Controls.Add(label1);
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1125, 153);
            pnlEncabezado.TabIndex = 0;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(401, 74);
            label2.Name = "label2";
            label2.Size = new Size(263, 40);
            label2.TabIndex = 1;
            label2.Text = "Registros de pedidos";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(171, 29);
            label1.MinimumSize = new Size(5, 10);
            label1.Name = "label1";
            label1.Size = new Size(750, 56);
            label1.TabIndex = 0;
            label1.Text = "Pizzeria La Toscana";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // grbCliente
            // 
            grbCliente.Controls.Add(nudCantidad);
            grbCliente.Controls.Add(label5);
            grbCliente.Controls.Add(txtTelefono);
            grbCliente.Controls.Add(txtNombreCompleto);
            grbCliente.Controls.Add(label4);
            grbCliente.Controls.Add(label3);
            grbCliente.ForeColor = Color.Crimson;
            grbCliente.Location = new Point(12, 198);
            grbCliente.Name = "grbCliente";
            grbCliente.Size = new Size(1125, 155);
            grbCliente.TabIndex = 1;
            grbCliente.TabStop = false;
            grbCliente.Text = "Datos Del Pedido";
            grbCliente.Enter += grbCliente_Enter;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(807, 98);
            nudCantidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(180, 31);
            nudCantidad.TabIndex = 5;
            nudCantidad.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(702, 98);
            label5.Name = "label5";
            label5.Size = new Size(87, 25);
            label5.TabIndex = 4;
            label5.Text = "Cantidad:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(187, 92);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(263, 31);
            txtTelefono.TabIndex = 3;
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(187, 46);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(875, 31);
            txtNombreCompleto.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(15, 92);
            label4.Name = "label4";
            label4.Size = new Size(83, 25);
            label4.TabIndex = 1;
            label4.Text = "Telefono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(15, 46);
            label3.Name = "label3";
            label3.Size = new Size(166, 25);
            label3.TabIndex = 0;
            label3.Text = "Nombre Completo:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbFamiliar);
            groupBox1.Controls.Add(rdbMediana);
            groupBox1.Controls.Add(rdbPersonal);
            groupBox1.ForeColor = Color.Crimson;
            groupBox1.Location = new Point(12, 375);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(303, 190);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tamaño";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // rdbFamiliar
            // 
            rdbFamiliar.AutoSize = true;
            rdbFamiliar.ForeColor = Color.Black;
            rdbFamiliar.Location = new Point(6, 112);
            rdbFamiliar.Name = "rdbFamiliar";
            rdbFamiliar.Size = new Size(97, 29);
            rdbFamiliar.TabIndex = 2;
            rdbFamiliar.TabStop = true;
            rdbFamiliar.Text = "Familiar";
            rdbFamiliar.UseVisualStyleBackColor = true;
            // 
            // rdbMediana
            // 
            rdbMediana.AutoSize = true;
            rdbMediana.ForeColor = Color.Black;
            rdbMediana.Location = new Point(6, 77);
            rdbMediana.Name = "rdbMediana";
            rdbMediana.Size = new Size(105, 29);
            rdbMediana.TabIndex = 1;
            rdbMediana.TabStop = true;
            rdbMediana.Text = "Mediana";
            rdbMediana.UseVisualStyleBackColor = true;
            // 
            // rdbPersonal
            // 
            rdbPersonal.AutoSize = true;
            rdbPersonal.ForeColor = Color.Black;
            rdbPersonal.Location = new Point(6, 42);
            rdbPersonal.Name = "rdbPersonal";
            rdbPersonal.Size = new Size(103, 29);
            rdbPersonal.TabIndex = 0;
            rdbPersonal.TabStop = true;
            rdbPersonal.Text = "Personal";
            rdbPersonal.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkVegetales);
            groupBox2.Controls.Add(chkPepperoni);
            groupBox2.Controls.Add(chkQuesoExtra);
            groupBox2.Enabled = false;
            groupBox2.ForeColor = Color.Crimson;
            groupBox2.Location = new Point(413, 375);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(303, 190);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Extra";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.ForeColor = Color.Black;
            chkVegetales.Location = new Point(6, 105);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(113, 29);
            chkVegetales.TabIndex = 2;
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.ForeColor = Color.Black;
            chkPepperoni.Location = new Point(6, 69);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(118, 29);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkQuesoExtra
            // 
            chkQuesoExtra.AutoSize = true;
            chkQuesoExtra.ForeColor = Color.Black;
            chkQuesoExtra.Location = new Point(6, 34);
            chkQuesoExtra.Name = "chkQuesoExtra";
            chkQuesoExtra.Size = new Size(133, 29);
            chkQuesoExtra.TabIndex = 0;
            chkQuesoExtra.Text = "Queso Extra";
            chkQuesoExtra.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rdbEnElLocal);
            groupBox3.Controls.Add(rdbADomicilio);
            groupBox3.Controls.Add(rdbParaLlevar);
            groupBox3.ForeColor = Color.Crimson;
            groupBox3.Location = new Point(819, 375);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(303, 190);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Entrega";
            // 
            // rdbEnElLocal
            // 
            rdbEnElLocal.AutoSize = true;
            rdbEnElLocal.ForeColor = Color.Black;
            rdbEnElLocal.Location = new Point(6, 114);
            rdbEnElLocal.Name = "rdbEnElLocal";
            rdbEnElLocal.Size = new Size(117, 29);
            rdbEnElLocal.TabIndex = 5;
            rdbEnElLocal.TabStop = true;
            rdbEnElLocal.Text = "En el locar";
            rdbEnElLocal.UseVisualStyleBackColor = true;
            // 
            // rdbADomicilio
            // 
            rdbADomicilio.AutoSize = true;
            rdbADomicilio.ForeColor = Color.Black;
            rdbADomicilio.Location = new Point(6, 79);
            rdbADomicilio.Name = "rdbADomicilio";
            rdbADomicilio.Size = new Size(127, 29);
            rdbADomicilio.TabIndex = 4;
            rdbADomicilio.TabStop = true;
            rdbADomicilio.Text = "A domicilio";
            rdbADomicilio.UseVisualStyleBackColor = true;
            // 
            // rdbParaLlevar
            // 
            rdbParaLlevar.AutoSize = true;
            rdbParaLlevar.ForeColor = Color.Black;
            rdbParaLlevar.Location = new Point(6, 44);
            rdbParaLlevar.Name = "rdbParaLlevar";
            rdbParaLlevar.Size = new Size(116, 29);
            rdbParaLlevar.TabIndex = 3;
            rdbParaLlevar.TabStop = true;
            rdbParaLlevar.Text = "Para llevar";
            rdbParaLlevar.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.MistyRose;
            pnlResumen.BorderStyle = BorderStyle.Fixed3D;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(label9);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(label8);
            pnlResumen.Controls.Add(label7);
            pnlResumen.Controls.Add(label6);
            pnlResumen.ForeColor = Color.Firebrick;
            pnlResumen.Location = new Point(12, 583);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(1125, 225);
            pnlResumen.TabIndex = 2;
            pnlResumen.Visible = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Arial Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(299, 159);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(130, 40);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "label12";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(21, 159);
            label9.Name = "label9";
            label9.Size = new Size(272, 40);
            label9.TabIndex = 6;
            label9.Text = "TOTAL A PAGAR:";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.ForeColor = Color.Black;
            lblRecargo.Location = new Point(205, 118);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(69, 25);
            lblRecargo.TabIndex = 5;
            lblRecargo.Text = "label11";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.ForeColor = Color.Black;
            lblDescuento.Location = new Point(205, 67);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(69, 25);
            lblDescuento.TabIndex = 4;
            lblDescuento.Text = "label10";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.ForeColor = Color.Black;
            lblSubtotal.Location = new Point(215, 22);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(59, 25);
            lblSubtotal.TabIndex = 3;
            lblSubtotal.Text = "label9";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Black;
            label8.Location = new Point(21, 118);
            label8.Name = "label8";
            label8.Size = new Size(80, 25);
            label8.TabIndex = 2;
            label8.Text = "Recargo:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Black;
            label7.Location = new Point(20, 67);
            label7.Name = "label7";
            label7.Size = new Size(100, 25);
            label7.TabIndex = 1;
            label7.Text = "Descuento:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Black;
            label6.Location = new Point(20, 22);
            label6.Name = "label6";
            label6.Size = new Size(83, 25);
            label6.TabIndex = 0;
            label6.Text = "Subtotal:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.MistyRose;
            pnlBotones.BorderStyle = BorderStyle.Fixed3D;
            pnlBotones.Controls.Add(button3);
            pnlBotones.Controls.Add(button2);
            pnlBotones.Controls.Add(button1);
            pnlBotones.ForeColor = Color.Firebrick;
            pnlBotones.Location = new Point(12, 832);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(1120, 99);
            pnlBotones.TabIndex = 8;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(224, 224, 224);
            button3.Font = new Font("Arial Narrow", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.Black;
            button3.Location = new Point(683, 12);
            button3.Name = "button3";
            button3.Size = new Size(219, 70);
            button3.TabIndex = 2;
            button3.Text = "Salir";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(224, 224, 224);
            button2.Font = new Font("Arial Narrow", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(405, 12);
            button2.Name = "button2";
            button2.Size = new Size(219, 70);
            button2.TabIndex = 1;
            button2.Text = "Limpiar";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(224, 224, 224);
            button1.Font = new Font("Arial Narrow", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(127, 12);
            button1.Name = "button1";
            button1.Size = new Size(219, 70);
            button1.TabIndex = 0;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1149, 1050);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(grbCliente);
            Controls.Add(pnlEncabezado);
            Name = "Form1";
            Text = "La Toscana - Pedidos";
            Load += Form1_Load;
            pnlEncabezado.ResumeLayout(false);
            grbCliente.ResumeLayout(false);
            grbCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label label2;
        private Label label1;
        private GroupBox grbCliente;
        private NumericUpDown nudCantidad;
        private Label label5;
        private TextBox txtTelefono;
        private TextBox txtNombreCompleto;
        private Label label4;
        private Label label3;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private RadioButton rdbFamiliar;
        private RadioButton rdbMediana;
        private RadioButton rdbPersonal;
        private CheckBox chkQuesoExtra;
        private CheckBox chkVegetales;
        private CheckBox chkPepperoni;
        private RadioButton rdbEnElLocal;
        private RadioButton rdbADomicilio;
        private RadioButton rdbParaLlevar;
        private Panel pnlResumen;
        private Label lblRecargo;
        private Label lblDescuento;
        private Label lblSubtotal;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label lblTotal;
        private Label label9;
        private Panel pnlBotones;
        private Button button1;
        private Button button3;
        private Button button2;
    }
}
