namespace NominaQuincenal
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpEmpleado = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblContrato = new System.Windows.Forms.Label();
            this.txtEmpleado = new System.Windows.Forms.TextBox();
            this.rdbFijo = new System.Windows.Forms.RadioButton();
            this.rdbTemporal = new System.Windows.Forms.RadioButton();
            this.grpPago = new System.Windows.Forms.GroupBox();
            this.lblCargo = new System.Windows.Forms.Label();
            this.lblHoras = new System.Windows.Forms.Label();
            this.cmbCargo = new System.Windows.Forms.ComboBox();
            this.txtHoras = new System.Windows.Forms.TextBox();
            this.chkTransporte = new System.Windows.Forms.CheckBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.grpNomina = new System.Windows.Forms.GroupBox();
            this.lstNomina = new System.Windows.Forms.ListBox();
            this.grpResumen = new System.Windows.Forms.GroupBox();
            this.lblCapEmpleados = new System.Windows.Forms.Label();
            this.lblCapBruto = new System.Windows.Forms.Label();
            this.lblCapDeducciones = new System.Windows.Forms.Label();
            this.lblCapNeto = new System.Windows.Forms.Label();
            this.lblEmpleados = new System.Windows.Forms.Label();
            this.lblBruto = new System.Windows.Forms.Label();
            this.lblDeducciones = new System.Windows.Forms.Label();
            this.lblNeto = new System.Windows.Forms.Label();
            this.btnResumen = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpEmpleado.SuspendLayout();
            this.grpPago.SuspendLayout();
            this.grpNomina.SuspendLayout();
            this.grpResumen.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpEmpleado
            // 
            this.grpEmpleado.Controls.Add(this.lblNombre);
            this.grpEmpleado.Controls.Add(this.lblContrato);
            this.grpEmpleado.Controls.Add(this.txtEmpleado);
            this.grpEmpleado.Controls.Add(this.rdbFijo);
            this.grpEmpleado.Controls.Add(this.rdbTemporal);
            this.grpEmpleado.Location = new System.Drawing.Point(71, 48);
            this.grpEmpleado.Name = "grpEmpleado";
            this.grpEmpleado.Size = new System.Drawing.Size(294, 112);
            this.grpEmpleado.TabIndex = 0;
            this.grpEmpleado.TabStop = false;
            this.grpEmpleado.Text = "Datos del empleado";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(12, 28);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(67, 20);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblContrato
            // 
            this.lblContrato.AutoSize = true;
            this.lblContrato.Location = new System.Drawing.Point(12, 62);
            this.lblContrato.Name = "lblContrato";
            this.lblContrato.Size = new System.Drawing.Size(70, 20);
            this.lblContrato.TabIndex = 1;
            this.lblContrato.Text = "Contrato:";
            // 
            // txtEmpleado
            // 
            this.txtEmpleado.Location = new System.Drawing.Point(75, 25);
            this.txtEmpleado.Name = "txtEmpleado";
            this.txtEmpleado.Size = new System.Drawing.Size(200, 27);
            this.txtEmpleado.TabIndex = 0;
            // 
            // rdbFijo
            // 
            this.rdbFijo.AutoSize = true;
            this.rdbFijo.Checked = true;
            this.rdbFijo.Location = new System.Drawing.Point(75, 60);
            this.rdbFijo.Name = "rdbFijo";
            this.rdbFijo.Size = new System.Drawing.Size(54, 24);
            this.rdbFijo.TabIndex = 1;
            this.rdbFijo.TabStop = true;
            this.rdbFijo.Text = "Fijo";
            // 
            // rdbTemporal
            // 
            this.rdbTemporal.AutoSize = true;
            this.rdbTemporal.Location = new System.Drawing.Point(160, 60);
            this.rdbTemporal.Name = "rdbTemporal";
            this.rdbTemporal.Size = new System.Drawing.Size(93, 24);
            this.rdbTemporal.TabIndex = 2;
            this.rdbTemporal.Text = "Temporal";
            // 
            // grpPago
            // 
            this.grpPago.Controls.Add(this.lblCargo);
            this.grpPago.Controls.Add(this.lblHoras);
            this.grpPago.Controls.Add(this.cmbCargo);
            this.grpPago.Controls.Add(this.txtHoras);
            this.grpPago.Controls.Add(this.chkTransporte);
            this.grpPago.Controls.Add(this.btnRegistrar);
            this.grpPago.Location = new System.Drawing.Point(71, 182);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new System.Drawing.Size(290, 175);
            this.grpPago.TabIndex = 1;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Registro de pago";
            // 
            // lblCargo
            // 
            this.lblCargo.AutoSize = true;
            this.lblCargo.Location = new System.Drawing.Point(12, 28);
            this.lblCargo.Name = "lblCargo";
            this.lblCargo.Size = new System.Drawing.Size(52, 20);
            this.lblCargo.TabIndex = 0;
            this.lblCargo.Text = "Cargo:";
            // 
            // lblHoras
            // 
            this.lblHoras.AutoSize = true;
            this.lblHoras.Location = new System.Drawing.Point(12, 62);
            this.lblHoras.Name = "lblHoras";
            this.lblHoras.Size = new System.Drawing.Size(225, 20);
            this.lblHoras.TabIndex = 1;
            this.lblHoras.Text = "Horas trabajadas en la quincena:";
            // 
            // cmbCargo
            // 
            this.cmbCargo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCargo.Location = new System.Drawing.Point(75, 25);
            this.cmbCargo.Name = "cmbCargo";
            this.cmbCargo.Size = new System.Drawing.Size(200, 28);
            this.cmbCargo.TabIndex = 0;
            // 
            // txtHoras
            // 
            this.txtHoras.Location = new System.Drawing.Point(12, 82);
            this.txtHoras.Name = "txtHoras";
            this.txtHoras.Size = new System.Drawing.Size(110, 27);
            this.txtHoras.TabIndex = 1;
            // 
            // chkTransporte
            // 
            this.chkTransporte.AutoSize = true;
            this.chkTransporte.Location = new System.Drawing.Point(12, 115);
            this.chkTransporte.Name = "chkTransporte";
            this.chkTransporte.Size = new System.Drawing.Size(233, 24);
            this.chkTransporte.TabIndex = 2;
            this.chkTransporte.Text = "Recibe incentivo de transporte";
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(12, 140);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(262, 27);
            this.btnRegistrar.TabIndex = 3;
            this.btnRegistrar.Text = "Registrar empleado";
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // grpNomina
            // 
            this.grpNomina.Controls.Add(this.lstNomina);
            this.grpNomina.Location = new System.Drawing.Point(553, 75);
            this.grpNomina.Name = "grpNomina";
            this.grpNomina.Size = new System.Drawing.Size(285, 170);
            this.grpNomina.TabIndex = 2;
            this.grpNomina.TabStop = false;
            this.grpNomina.Text = "Nómina registrada";
            // 
            // lstNomina
            // 
            this.lstNomina.HorizontalScrollbar = true;
            this.lstNomina.ItemHeight = 20;
            this.lstNomina.Location = new System.Drawing.Point(10, 20);
            this.lstNomina.Name = "lstNomina";
            this.lstNomina.Size = new System.Drawing.Size(265, 124);
            this.lstNomina.TabIndex = 0;
            // 
            // grpResumen
            // 
            this.grpResumen.Controls.Add(this.lblCapEmpleados);
            this.grpResumen.Controls.Add(this.lblCapBruto);
            this.grpResumen.Controls.Add(this.lblCapDeducciones);
            this.grpResumen.Controls.Add(this.lblCapNeto);
            this.grpResumen.Controls.Add(this.lblEmpleados);
            this.grpResumen.Controls.Add(this.lblBruto);
            this.grpResumen.Controls.Add(this.lblDeducciones);
            this.grpResumen.Controls.Add(this.lblNeto);
            this.grpResumen.Location = new System.Drawing.Point(563, 333);
            this.grpResumen.Name = "grpResumen";
            this.grpResumen.Size = new System.Drawing.Size(285, 100);
            this.grpResumen.TabIndex = 3;
            this.grpResumen.TabStop = false;
            this.grpResumen.Text = "Resumen";
            // 
            // lblCapEmpleados
            // 
            this.lblCapEmpleados.AutoSize = true;
            this.lblCapEmpleados.Location = new System.Drawing.Point(12, 20);
            this.lblCapEmpleados.Name = "lblCapEmpleados";
            this.lblCapEmpleados.Size = new System.Drawing.Size(164, 20);
            this.lblCapEmpleados.TabIndex = 0;
            this.lblCapEmpleados.Text = "Empleados registrados:";
            // 
            // lblCapBruto
            // 
            this.lblCapBruto.AutoSize = true;
            this.lblCapBruto.Location = new System.Drawing.Point(12, 38);
            this.lblCapBruto.Name = "lblCapBruto";
            this.lblCapBruto.Size = new System.Drawing.Size(85, 20);
            this.lblCapBruto.TabIndex = 1;
            this.lblCapBruto.Text = "Total bruto:";
            // 
            // lblCapDeducciones
            // 
            this.lblCapDeducciones.AutoSize = true;
            this.lblCapDeducciones.Location = new System.Drawing.Point(12, 56);
            this.lblCapDeducciones.Name = "lblCapDeducciones";
            this.lblCapDeducciones.Size = new System.Drawing.Size(132, 20);
            this.lblCapDeducciones.TabIndex = 2;
            this.lblCapDeducciones.Text = "Total deducciones:";
            // 
            // lblCapNeto
            // 
            this.lblCapNeto.AutoSize = true;
            this.lblCapNeto.Location = new System.Drawing.Point(12, 74);
            this.lblCapNeto.Name = "lblCapNeto";
            this.lblCapNeto.Size = new System.Drawing.Size(79, 20);
            this.lblCapNeto.TabIndex = 3;
            this.lblCapNeto.Text = "Total neto:";
            // 
            // lblEmpleados
            // 
            this.lblEmpleados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmpleados.Location = new System.Drawing.Point(150, 20);
            this.lblEmpleados.Name = "lblEmpleados";
            this.lblEmpleados.Size = new System.Drawing.Size(125, 18);
            this.lblEmpleados.TabIndex = 4;
            this.lblEmpleados.Text = "0";
            this.lblEmpleados.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBruto
            // 
            this.lblBruto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBruto.Location = new System.Drawing.Point(150, 38);
            this.lblBruto.Name = "lblBruto";
            this.lblBruto.Size = new System.Drawing.Size(125, 18);
            this.lblBruto.TabIndex = 5;
            this.lblBruto.Text = "RD$ 0.00";
            this.lblBruto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDeducciones
            // 
            this.lblDeducciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDeducciones.Location = new System.Drawing.Point(150, 56);
            this.lblDeducciones.Name = "lblDeducciones";
            this.lblDeducciones.Size = new System.Drawing.Size(125, 18);
            this.lblDeducciones.TabIndex = 6;
            this.lblDeducciones.Text = "RD$ 0.00";
            this.lblDeducciones.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNeto
            // 
            this.lblNeto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNeto.Location = new System.Drawing.Point(150, 74);
            this.lblNeto.Name = "lblNeto";
            this.lblNeto.Size = new System.Drawing.Size(125, 18);
            this.lblNeto.TabIndex = 7;
            this.lblNeto.Text = "RD$ 0.00";
            this.lblNeto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnResumen
            // 
            this.btnResumen.Location = new System.Drawing.Point(15, 522);
            this.btnResumen.Name = "btnResumen";
            this.btnResumen.Size = new System.Drawing.Size(286, 46);
            this.btnResumen.TabIndex = 4;
            this.btnResumen.Text = "Mostrar resumen";
            this.btnResumen.Click += new System.EventHandler(this.btnResumen_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(217, 522);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(286, 46);
            this.btnLimpiar.TabIndex = 5;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(420, 522);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(286, 46);
            this.btnSalir.TabIndex = 6;
            this.btnSalir.Text = "Salir";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(969, 612);
            this.Controls.Add(this.grpEmpleado);
            this.Controls.Add(this.grpPago);
            this.Controls.Add(this.grpNomina);
            this.Controls.Add(this.grpResumen);
            this.Controls.Add(this.btnResumen);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnSalir);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nómina Quincenal";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpEmpleado.ResumeLayout(false);
            this.grpEmpleado.PerformLayout();
            this.grpPago.ResumeLayout(false);
            this.grpPago.PerformLayout();
            this.grpNomina.ResumeLayout(false);
            this.grpResumen.ResumeLayout(false);
            this.grpResumen.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpEmpleado;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.GroupBox grpNomina;
        private System.Windows.Forms.GroupBox grpResumen;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblContrato;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.Label lblHoras;
        private System.Windows.Forms.Label lblCapEmpleados;
        private System.Windows.Forms.Label lblCapBruto;
        private System.Windows.Forms.Label lblCapDeducciones;
        private System.Windows.Forms.Label lblCapNeto;
        private System.Windows.Forms.Label lblEmpleados;
        private System.Windows.Forms.Label lblBruto;
        private System.Windows.Forms.Label lblDeducciones;
        private System.Windows.Forms.Label lblNeto;
        private System.Windows.Forms.TextBox txtEmpleado;
        private System.Windows.Forms.TextBox txtHoras;
        private System.Windows.Forms.RadioButton rdbFijo;
        private System.Windows.Forms.RadioButton rdbTemporal;
        private System.Windows.Forms.ComboBox cmbCargo;
        private System.Windows.Forms.CheckBox chkTransporte;
        private System.Windows.Forms.ListBox lstNomina;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
    }
}
