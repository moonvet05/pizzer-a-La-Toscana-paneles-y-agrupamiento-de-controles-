
using System;

namespace La_Toscana_pizzeria
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            rdbPersonal.CheckedChanged += Tamaño_CheckedChanged;
            rdbMediana.CheckedChanged += Tamaño_CheckedChanged;
            rdbFamiliar.CheckedChanged += Tamaño_CheckedChanged;

            button1.Click += btnCalcular_Click;
            button2.Click += btnLimpiar_Click;
            button3.Click += btnSalir_Click;

            groupBox2.Enabled = false;
            pnlResumen.Visible = false;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 2;
        }

        private void Tamaño_CheckedChanged(object? sender, EventArgs e)
        {
            groupBox2.Enabled =
                rdbPersonal.Checked ||
                rdbMediana.Checked ||
                rdbFamiliar.Checked;
        }

        private void btnCalcular_Click(object? sender, EventArgs e)
        {
            if (txtNombreCompleto.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre del cliente.");
                txtNombreCompleto.Focus();
                return;
            }

            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el teléfono del cliente.");
                txtTelefono.Focus();
                return;
            }

            if (!rdbPersonal.Checked &&
                !rdbMediana.Checked &&
                !rdbFamiliar.Checked)
            {
                MessageBox.Show("Seleccione el tamaño de la pizza.");
                return;
            }

            if (!rdbParaLlevar.Checked &&
                !rdbADomicilio.Checked &&
                !rdbEnElLocal.Checked)
            {
                MessageBox.Show("Seleccione el tipo de entrega.");
                return;
            }

            decimal precio = 0;

            if (rdbPersonal.Checked)
                precio = 250;
            else if (rdbMediana.Checked)
                precio = 450;
            else if (rdbFamiliar.Checked)
                precio = 700;

            decimal extras = 0;

            if (chkQuesoExtra.Checked)
                extras += 80;

            if (chkPepperoni.Checked)
                extras += 100;

            if (chkVegetales.Checked)
                extras += 60;

            int cantidad = (int)nudCantidad.Value;

            decimal subtotal = (precio + extras) * cantidad;
            decimal descuento = 0;
            decimal recargo = 0;

            if (rdbParaLlevar.Checked)
                descuento = subtotal * 0.05m;

            if (rdbADomicilio.Checked)
                recargo = 150;

            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = "RD$ " + subtotal.ToString("F2");
            lblDescuento.Text = "RD$ " + descuento.ToString("F2");
            lblRecargo.Text = "RD$ " + recargo.ToString("F2");
            lblTotal.Text = "RD$ " + total.ToString("F2");

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            txtNombreCompleto.Clear();
            txtTelefono.Clear();

            rdbPersonal.Checked = false;
            rdbMediana.Checked = false;
            rdbFamiliar.Checked = false;

            chkQuesoExtra.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;

            rdbParaLlevar.Checked = false;
            rdbADomicilio.Checked = false;
            rdbEnElLocal.Checked = false;

            nudCantidad.Value = 2;

            groupBox2.Enabled = false;
            pnlResumen.Visible = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            txtNombreCompleto.Focus();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
                this.Close();
        }

        private void label1_Click(object? sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object? sender, EventArgs e)
        {
        }

        private void groupBox2_Enter(object? sender, EventArgs e)
        {
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
        }

        private void grbCliente_Enter(object sender, EventArgs e)
        {

        }
    }
}
