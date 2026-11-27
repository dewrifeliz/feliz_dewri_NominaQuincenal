using System;
using System.Globalization;
using System.Windows.Forms;

namespace NominaQuincenal
{
    public partial class Form1 : Form
    {
        private const int HORAS_REGULARES = 88;
        private const int HORAS_MIN = 1;
        private const int HORAS_MAX = 120;
        private const double RECARGO_EXTRA = 1.35;
        private const double INCENTIVO_TRANSPORTE = 1500;
        private const double TASA_AFP = 0.0287;
        private const double TASA_SFS = 0.0304;
        private const double TARIFA_AUXILIAR = 180;
        private const double TARIFA_TECNICO = 250;
        private const double TARIFA_SUPERVISOR = 350;
        private const double TARIFA_GERENTE = 500;

        private int totalEmpleados = 0;
        private double totalBruto = 0;
        private double totalDeducciones = 0;
        private double totalNeto = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private string Moneda(double valor)
        {
            return "RD$ " + valor.ToString("N2", CultureInfo.InvariantCulture);
        }

        private void RestablecerResumen()
        {
            lblEmpleados.Text = "0";
            lblBruto.Text = Moneda(0);
            lblDeducciones.Text = Moneda(0);
            lblNeto.Text = Moneda(0);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCargo.Items.Add("Auxiliar");
            cmbCargo.Items.Add("Técnico");
            cmbCargo.Items.Add("Supervisor");
            cmbCargo.Items.Add("Gerente");
            cmbCargo.SelectedIndex = -1;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtEmpleado.Text.Trim();
            if (nombre == "")
            {
                MessageBox.Show("Debe escribir el nombre del empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmpleado.Focus();
                return;
            }

            if (!rdbFijo.Checked && !rdbTemporal.Checked)
            {
                MessageBox.Show("Debe seleccionar el tipo de contrato.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCargo.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un cargo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCargo.Focus();
                return;
            }

            int horas;
            if (!int.TryParse(txtHoras.Text.Trim(), out horas) || horas < HORAS_MIN || horas > HORAS_MAX)
            {
                MessageBox.Show("Las horas deben ser un número entero entre " + HORAS_MIN + " y " + HORAS_MAX + ".", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoras.Focus();
                return;
            }

            string cargo = cmbCargo.SelectedItem.ToString();
            double tarifa;
            switch (cargo)
            {
                case "Auxiliar": tarifa = TARIFA_AUXILIAR; break;
                case "Técnico": tarifa = TARIFA_TECNICO; break;
                case "Supervisor": tarifa = TARIFA_SUPERVISOR; break;
                default: tarifa = TARIFA_GERENTE; break;
            }

            int horasRegulares = Math.Min(horas, HORAS_REGULARES);
            int horasExtra = Math.Max(horas - HORAS_REGULARES, 0);

            double salarioRegular = horasRegulares * tarifa;
            double pagoExtra = horasExtra * tarifa * RECARGO_EXTRA;
            double incentivo = chkTransporte.Checked ? INCENTIVO_TRANSPORTE : 0;
            double bruto = salarioRegular + pagoExtra + incentivo;

            double deducciones = 0;
            if (rdbFijo.Checked)
            {
                deducciones = (salarioRegular + pagoExtra) * (TASA_AFP + TASA_SFS);
            }

            double neto = bruto - deducciones;

            lstNomina.Items.Add(nombre + " · " + cargo + " · " + Moneda(neto));

            totalEmpleados++;
            totalBruto += bruto;
            totalDeducciones += deducciones;
            totalNeto += neto;

            txtEmpleado.Clear();
            cmbCargo.SelectedIndex = -1;
            txtHoras.Clear();
            chkTransporte.Checked = false;
            rdbFijo.Checked = true;
            txtEmpleado.Focus();
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (totalEmpleados == 0)
            {
                MessageBox.Show("No hay empleados registrados.", "Resumen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblEmpleados.Text = totalEmpleados.ToString();
            lblBruto.Text = Moneda(totalBruto);
            lblDeducciones.Text = Moneda(totalDeducciones);
            lblNeto.Text = Moneda(totalNeto);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEmpleado.Clear();
            rdbFijo.Checked = true;
            cmbCargo.SelectedIndex = -1;
            txtHoras.Clear();
            chkTransporte.Checked = false;
            lstNomina.Items.Clear();

            totalEmpleados = 0;
            totalBruto = 0;
            totalDeducciones = 0;
            totalNeto = 0;

            RestablecerResumen();
            txtEmpleado.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
