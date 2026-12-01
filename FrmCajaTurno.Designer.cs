
using System.Drawing;
using System.Windows.Forms;

namespace RESTAURANTEFINAL
{
    partial class FrmCajaTurno
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Código del diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.pnlEstado = new Panel();
            this.lblEstado = new Label();
            this.lblTurno = new Label();
            this.btnActualizar = new Button();
            this.btnHistorial = new Button();
            this.chkConteo = new CheckBox();

            this.pnlContenido = new Panel();

            // Controles de apertura
            this.pnlApertura = new Panel();
            this.grpApertura = new GroupBox();
            this.lblResponsable = new Label();
            this.lblSede = new Label();
            this.lblMontoInicial = new Label();
            this.lblObsApertura = new Label();
            this.txtResponsable = new TextBox();
            this.txtSede = new TextBox();
            this.nudMontoInicial = new NumericUpDown();
            this.txtObsApertura = new TextBox();
            this.btnAbrir = new Button();

            // Controles del turno abierto
            this.pnlTurno = new Panel();
            this.tlpIndicadores = new TableLayoutPanel();

            this.lblInicial = new Label();
            this.lblTotalVentas = new Label();
            this.lblTotalEfectivo = new Label();
            this.lblEsperado = new Label();

            this.grpVentas = new GroupBox();
            this.dgvPagos = new DataGridView();
            this.lblCantidadVentas = new Label();

            this.grpCierre = new GroupBox();
            this.lblContado = new Label();
            this.nudEfectivoContado = new NumericUpDown();
            this.lblDiferencia = new Label();
            this.lblObsCierre = new Label();
            this.txtObsCierre = new TextBox();
            this.btnCerrar = new Button();

            this.colMetodo = new DataGridViewTextBoxColumn();
            this.colCantidad = new DataGridViewTextBoxColumn();
            this.colImporte = new DataGridViewTextBoxColumn();

            this.pnlEstado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlApertura.SuspendLayout();
            this.grpApertura.SuspendLayout();
            this.pnlTurno.SuspendLayout();
            this.tlpIndicadores.SuspendLayout();
            this.grpVentas.SuspendLayout();
            this.grpCierre.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                this.nudMontoInicial).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                this.nudEfectivoContado).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                this.dgvPagos).BeginInit();

            this.SuspendLayout();

            // ------------------------------------------------ Estado

            this.pnlEstado.BackColor = Color.White;
            this.pnlEstado.Dock = DockStyle.Top;
            this.pnlEstado.Height = 86;
            this.pnlEstado.Size = new Size(1050, 86);
            this.pnlEstado.Name = "pnlEstado";

            this.lblEstado.Location = new Point(16, 12);
            this.lblEstado.Size = new Size(650, 30);
            this.lblEstado.Font = new Font(
                "Segoe UI", 16F, FontStyle.Bold);
            this.lblEstado.Text = "Consultando caja...";
            this.lblEstado.Name = "lblEstado";

            this.lblTurno.Location = new Point(18, 48);
            this.lblTurno.Size = new Size(680, 26);
            this.lblTurno.Anchor = AnchorStyles.Top
                | AnchorStyles.Left | AnchorStyles.Right;
            this.lblTurno.ForeColor = Color.FromArgb(97, 97, 97);
            this.lblTurno.Name = "lblTurno";

            this.btnActualizar.Location = new Point(876, 22);
            this.btnActualizar.Size = new Size(150, 38);
            this.btnActualizar.Anchor = AnchorStyles.Top
                | AnchorStyles.Right;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Click +=
                new System.EventHandler(this.btnActualizar_Click);

            this.btnHistorial.Location = new Point(714, 22);
            this.btnHistorial.Size = new Size(150, 38);
            this.btnHistorial.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;
            this.btnHistorial.Text = "Historial";
            this.btnHistorial.Name = "btnHistorial";
            this.btnHistorial.Visible = false;
            this.btnHistorial.Click +=
                new System.EventHandler(this.btnHistorial_Click);

            this.pnlEstado.Controls.Add(this.lblEstado);
            this.pnlEstado.Controls.Add(this.lblTurno);
            this.pnlEstado.Controls.Add(this.btnActualizar);
            this.pnlEstado.Controls.Add(this.btnHistorial);

            // --------------------------------------------- Contenido

            this.pnlContenido.Dock = DockStyle.Fill;
            this.pnlContenido.Padding = new Padding(12);
            this.pnlContenido.Name = "pnlContenido";

            // ---------------------------------------------- Apertura

            this.pnlApertura.Dock = DockStyle.Fill;
            this.pnlApertura.AutoScroll = true;
            this.pnlApertura.Name = "pnlApertura";

            this.grpApertura.BackColor = Color.White;
            this.grpApertura.Dock = DockStyle.Top;
            this.grpApertura.Height = 410;
            this.grpApertura.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);
            this.grpApertura.Text = "Apertura de turno de caja";
            this.grpApertura.Name = "grpApertura";

            this.lblResponsable.AutoSize = true;
            this.lblResponsable.Location = new Point(22, 43);
            this.lblResponsable.Text = "Usuario responsable";

            this.txtResponsable.Location = new Point(210, 38);
            this.txtResponsable.Size = new Size(460, 30);
            this.txtResponsable.ReadOnly = true;
            this.txtResponsable.Font = new Font("Segoe UI", 10F);
            this.txtResponsable.Name = "txtResponsable";

            this.lblSede.AutoSize = true;
            this.lblSede.Location = new Point(22, 88);
            this.lblSede.Text = "Sede";

            this.txtSede.Location = new Point(210, 83);
            this.txtSede.Size = new Size(460, 30);
            this.txtSede.ReadOnly = true;
            this.txtSede.Font = new Font("Segoe UI", 10F);
            this.txtSede.Name = "txtSede";

            this.lblMontoInicial.AutoSize = true;
            this.lblMontoInicial.Location = new Point(22, 133);
            this.lblMontoInicial.Text = "Monto inicial (S/)";

            this.nudMontoInicial.Location = new Point(210, 128);
            this.nudMontoInicial.Size = new Size(220, 30);
            this.nudMontoInicial.DecimalPlaces = 2;
            this.nudMontoInicial.Maximum = 9999999999.99m;
            this.nudMontoInicial.Minimum = 0;
            this.nudMontoInicial.ThousandsSeparator = true;
            this.nudMontoInicial.Font = new Font("Segoe UI", 12F);
            this.nudMontoInicial.Name = "nudMontoInicial";

            this.lblObsApertura.AutoSize = true;
            this.lblObsApertura.Location = new Point(22, 181);
            this.lblObsApertura.Text = "Observaciones";

            this.txtObsApertura.Location = new Point(210, 176);
            this.txtObsApertura.Size = new Size(460, 108);
            this.txtObsApertura.Multiline = true;
            this.txtObsApertura.MaxLength = 250;
            this.txtObsApertura.ScrollBars = ScrollBars.Vertical;
            this.txtObsApertura.Font = new Font("Segoe UI", 10F);
            this.txtObsApertura.Name = "txtObsApertura";

            this.btnAbrir.Location = new Point(210, 310);
            this.btnAbrir.Size = new Size(220, 45);
            this.btnAbrir.Text = "Abrir caja";
            this.btnAbrir.Name = "btnAbrir";
            this.btnAbrir.Click +=
                new System.EventHandler(this.btnAbrir_Click);

            this.grpApertura.Controls.Add(this.lblResponsable);
            this.grpApertura.Controls.Add(this.txtResponsable);
            this.grpApertura.Controls.Add(this.lblSede);
            this.grpApertura.Controls.Add(this.txtSede);
            this.grpApertura.Controls.Add(this.lblMontoInicial);
            this.grpApertura.Controls.Add(this.nudMontoInicial);
            this.grpApertura.Controls.Add(this.lblObsApertura);
            this.grpApertura.Controls.Add(this.txtObsApertura);
            this.grpApertura.Controls.Add(this.btnAbrir);

            this.pnlApertura.Controls.Add(this.grpApertura);

            this.chkConteo.Location = new Point(16, 89);
            this.chkConteo.Size = new Size(316, 25);
            this.chkConteo.Text = "Confirmo el efectivo contado";
            this.chkConteo.Font = new Font("Segoe UI", 9F);
            this.chkConteo.Name = "chkConteo";
            this.chkConteo.Checked = false;
            this.chkConteo.CheckedChanged +=
                new System.EventHandler(this.chkConteo_CheckedChanged);

            // ------------------------------------------ Turno abierto

            this.pnlTurno.Dock = DockStyle.Fill;
            this.pnlTurno.Visible = false;
            this.pnlTurno.Name = "pnlTurno";

            // Indicadores superiores

            this.tlpIndicadores.Dock = DockStyle.Top;
            this.tlpIndicadores.Height = 100;
            this.tlpIndicadores.ColumnCount = 4;
            this.tlpIndicadores.RowCount = 1;
            this.tlpIndicadores.Padding = new Padding(0, 0, 0, 12);
            this.tlpIndicadores.Name = "tlpIndicadores";

            this.tlpIndicadores.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));
            this.tlpIndicadores.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));
            this.tlpIndicadores.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));
            this.tlpIndicadores.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));

            this.tlpIndicadores.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.lblInicial.Dock = DockStyle.Fill;
            this.lblInicial.BackColor = Color.White;
            this.lblInicial.TextAlign = ContentAlignment.MiddleCenter;
            this.lblInicial.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);
            this.lblInicial.Text = "Monto inicial\nS/ 0.00";
            this.lblInicial.Margin = new Padding(0, 0, 6, 0);

            this.lblTotalVentas.Dock = DockStyle.Fill;
            this.lblTotalVentas.BackColor = Color.White;
            this.lblTotalVentas.TextAlign =
                ContentAlignment.MiddleCenter;
            this.lblTotalVentas.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);
            this.lblTotalVentas.Text = "Total vendido\nS/ 0.00";
            this.lblTotalVentas.Margin = new Padding(3, 0, 3, 0);

            this.lblTotalEfectivo.Dock = DockStyle.Fill;
            this.lblTotalEfectivo.BackColor = Color.White;
            this.lblTotalEfectivo.TextAlign =
                ContentAlignment.MiddleCenter;
            this.lblTotalEfectivo.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);
            this.lblTotalEfectivo.Text =
                "Ventas en efectivo\nS/ 0.00";
            this.lblTotalEfectivo.Margin = new Padding(3, 0, 3, 0);

            this.lblEsperado.Dock = DockStyle.Fill;
            this.lblEsperado.BackColor = Color.White;
            this.lblEsperado.TextAlign =
                ContentAlignment.MiddleCenter;
            this.lblEsperado.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);
            this.lblEsperado.Text = "Efectivo esperado\nS/ 0.00";
            this.lblEsperado.Margin = new Padding(6, 0, 0, 0);

            this.tlpIndicadores.Controls.Add(this.lblInicial, 0, 0);
            this.tlpIndicadores.Controls.Add(this.lblTotalVentas, 1, 0);
            this.tlpIndicadores.Controls.Add(
                this.lblTotalEfectivo, 2, 0);
            this.tlpIndicadores.Controls.Add(this.lblEsperado, 3, 0);

            // ---------------------------------------- Tabla de ventas

            this.grpVentas.Dock = DockStyle.Fill;
            this.grpVentas.BackColor = Color.White;
            this.grpVentas.Padding = new Padding(12);
            this.grpVentas.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);
            this.grpVentas.Text = "Ventas por método de pago";
            this.grpVentas.Name = "grpVentas";

            this.dgvPagos.Dock = DockStyle.Fill;
            this.dgvPagos.AutoGenerateColumns = false;
            this.dgvPagos.ReadOnly = true;
            this.dgvPagos.AllowUserToAddRows = false;
            this.dgvPagos.AllowUserToDeleteRows = false;
            this.dgvPagos.RowHeadersVisible = false;
            this.dgvPagos.BackgroundColor = Color.White;
            this.dgvPagos.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPagos.RowTemplate.Height = 32;
            this.dgvPagos.Name = "dgvPagos";

            this.colMetodo.Name = "colMetodo";
            this.colMetodo.HeaderText = "Método de pago";
            this.colMetodo.DataPropertyName = "Nom_Metodo_Pago";
            this.colMetodo.FillWeight = 55F;

            this.colCantidad.Name = "colCantidad";
            this.colCantidad.HeaderText = "Ventas";
            this.colCantidad.DataPropertyName = "Cantidad_Ventas";
            this.colCantidad.FillWeight = 17F;
            this.colCantidad.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.colImporte.Name = "colImporte";
            this.colImporte.HeaderText = "Importe (S/)";
            this.colImporte.DataPropertyName = "Importe";
            this.colImporte.FillWeight = 28F;
            this.colImporte.DefaultCellStyle.Format = "N2";
            this.colImporte.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvPagos.Columns.AddRange(
                new DataGridViewColumn[] {
                    this.colMetodo,
                    this.colCantidad,
                    this.colImporte
                });

            this.lblCantidadVentas.Dock = DockStyle.Bottom;
            this.lblCantidadVentas.Height = 44;
            this.lblCantidadVentas.BackColor =
                Color.FromArgb(245, 245, 245);
            this.lblCantidadVentas.TextAlign =
                ContentAlignment.MiddleLeft;
            this.lblCantidadVentas.Padding = new Padding(8);
            this.lblCantidadVentas.Text = "0 ventas";

            this.grpVentas.Controls.Add(this.dgvPagos);
            this.grpVentas.Controls.Add(this.lblCantidadVentas);

            // ----------------------------------------------- Cierre

            this.grpCierre.Dock = DockStyle.Right;
            this.grpCierre.Width = 350;
            this.grpCierre.AutoSize = false;
            this.grpCierre.BackColor = Color.White;
            this.grpCierre.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);
            this.grpCierre.Text = "Cierre y cuadre de caja";
            this.grpCierre.Name = "grpCierre";

            this.lblContado.Location = new Point(16, 28);
            this.lblContado.Size = new Size(310, 25);
            this.lblContado.Text = "Efectivo contado (S/)";

            this.nudEfectivoContado.Location = new Point(16, 55);
            this.nudEfectivoContado.Size = new Size(316, 35);
            this.nudEfectivoContado.DecimalPlaces = 2;
            this.nudEfectivoContado.Maximum = 9999999999.99m;
            this.nudEfectivoContado.Minimum = 0;
            this.nudEfectivoContado.ThousandsSeparator = true;
            this.nudEfectivoContado.Font = new Font("Segoe UI", 14F);
            this.nudEfectivoContado.Name = "nudEfectivoContado";
            this.nudEfectivoContado.ValueChanged +=
                new System.EventHandler(
                    this.nudEfectivoContado_ValueChanged);

            this.lblDiferencia.Location = new Point(16, 120);
            this.lblDiferencia.Size = new Size(316, 60);
            this.lblDiferencia.BackColor =
                Color.FromArgb(245, 245, 245);
            this.lblDiferencia.TextAlign =
                ContentAlignment.MiddleCenter;
            this.lblDiferencia.Font = new Font(
                "Segoe UI", 13F, FontStyle.Bold);
            this.lblDiferencia.Text = "Diferencia\nS/ 0.00";

            this.lblObsCierre.AutoSize = true;
            this.lblObsCierre.Location = new Point(16, 188);
            this.lblObsCierre.Text = "Observaciones";

            this.txtObsCierre.Location = new Point(16, 210);
            this.txtObsCierre.Size = new Size(316, 65);
            this.txtObsCierre.Multiline = true;
            this.txtObsCierre.MaxLength = 250;
            this.txtObsCierre.ScrollBars = ScrollBars.Vertical;
            this.txtObsCierre.Font = new Font("Segoe UI", 10F);
            this.txtObsCierre.Name = "txtObsCierre";

            this.btnCerrar.Location = new Point(16, 292);
            this.btnCerrar.Size = new Size(316, 44);
            this.btnCerrar.Text = "Cerrar caja";
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Click +=
                new System.EventHandler(this.btnCerrar_Click);

            this.grpCierre.Controls.Add(this.lblContado);
            this.grpCierre.Controls.Add(this.nudEfectivoContado);
            this.grpCierre.Controls.Add(this.lblDiferencia);
            this.grpCierre.Controls.Add(this.lblObsCierre);
            this.grpCierre.Controls.Add(this.txtObsCierre);
            this.grpCierre.Controls.Add(this.btnCerrar);
            this.grpCierre.Controls.Add(this.chkConteo);

            this.pnlTurno.Controls.Add(this.grpVentas);
            this.pnlTurno.Controls.Add(this.grpCierre);
            this.pnlTurno.Controls.Add(this.tlpIndicadores);

            this.pnlContenido.Controls.Add(this.pnlTurno);
            this.pnlContenido.Controls.Add(this.pnlApertura);

            // ----------------------------------------- FrmCajaTurno

            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.ClientSize = new Size(1050, 692);
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "FrmCajaTurno";
            this.Text = "Control de caja";

            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEstado);

            this.Load +=
                new System.EventHandler(this.FrmCajaTurno_Load);

            ((System.ComponentModel.ISupportInitialize)
                this.nudMontoInicial).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                this.nudEfectivoContado).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                this.dgvPagos).EndInit();

            this.grpCierre.ResumeLayout(false);
            this.grpCierre.PerformLayout();
            this.grpVentas.ResumeLayout(false);
            this.tlpIndicadores.ResumeLayout(false);
            this.pnlTurno.ResumeLayout(false);
            this.grpApertura.ResumeLayout(false);
            this.grpApertura.PerformLayout();
            this.pnlApertura.ResumeLayout(false);
            this.pnlContenido.ResumeLayout(false);
            this.pnlEstado.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlEstado;
        private Label lblEstado;
        private Label lblTurno;
        private Button btnActualizar;

        private Button btnHistorial;

        private Panel pnlContenido;
        private Panel pnlApertura;
        private GroupBox grpApertura;

        private Label lblResponsable;
        private Label lblSede;
        private Label lblMontoInicial;
        private Label lblObsApertura;

        private CheckBox chkConteo;

        private TextBox txtResponsable;
        private TextBox txtSede;
        private NumericUpDown nudMontoInicial;
        private TextBox txtObsApertura;
        private Button btnAbrir;

        private Panel pnlTurno;
        private TableLayoutPanel tlpIndicadores;

        private Label lblInicial;
        private Label lblTotalVentas;
        private Label lblTotalEfectivo;
        private Label lblEsperado;

        private GroupBox grpVentas;
        private DataGridView dgvPagos;
        private Label lblCantidadVentas;

        private GroupBox grpCierre;
        private Label lblContado;
        private NumericUpDown nudEfectivoContado;
        private Label lblDiferencia;
        private Label lblObsCierre;
        private TextBox txtObsCierre;
        private Button btnCerrar;

        private DataGridViewTextBoxColumn colMetodo;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewTextBoxColumn colImporte;
    }
}
