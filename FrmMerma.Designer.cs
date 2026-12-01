using System;
using System.Drawing;
using System.Windows.Forms;

namespace RESTAURANTEFINAL
{
    partial class FrmMerma
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSuperior;
        private Label lblTitulo;
        private Label lblSede;
        private ComboBox cboSede;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnRefrescar;

        private SplitContainer splitPrincipal;
        private GroupBox grpRegistro;
        private Label lblInsumo;
        private ComboBox cboInsumo;
        private Label lblStockActual;
        private Label lblStockValor;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblMotivo;
        private ComboBox cboMotivo;
        private Label lblComentario;
        private TextBox txtComentario;
        private Button btnRegistrar;
        private Button btnLimpiar;

        private GroupBox grpHistorial;
        private DataGridView dgvMermas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSuperior = new Panel();
            this.lblTitulo = new Label();
            this.lblSede = new Label();
            this.cboSede = new ComboBox();
            this.lblBuscar = new Label();
            this.txtBuscar = new TextBox();
            this.btnRefrescar = new Button();

            this.splitPrincipal = new SplitContainer();
            this.grpRegistro = new GroupBox();
            this.lblInsumo = new Label();
            this.cboInsumo = new ComboBox();
            this.lblStockActual = new Label();
            this.lblStockValor = new Label();
            this.lblCantidad = new Label();
            this.nudCantidad = new NumericUpDown();
            this.lblMotivo = new Label();
            this.cboMotivo = new ComboBox();
            this.lblComentario = new Label();
            this.txtComentario = new TextBox();
            this.btnRegistrar = new Button();
            this.btnLimpiar = new Button();

            this.grpHistorial = new GroupBox();
            this.dgvMermas = new DataGridView();

            this.pnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).BeginInit();
            this.splitPrincipal.Panel1.SuspendLayout();
            this.splitPrincipal.Panel2.SuspendLayout();
            this.splitPrincipal.SuspendLayout();
            this.grpRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.grpHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMermas)).BeginInit();
            this.SuspendLayout();

            // pnlSuperior
            this.pnlSuperior.BackColor = Color.White;
            this.pnlSuperior.Dock = DockStyle.Top;
            this.pnlSuperior.Height = 64;
            this.pnlSuperior.Padding = new Padding(16, 12, 16, 12);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTitulo.Location = new Point(16, 18);
            this.lblTitulo.Text = "Control de Mermas";

            this.lblSede.AutoSize = true;
            this.lblSede.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblSede.Location = new Point(230, 21);
            this.lblSede.Text = "Sede:";

            this.cboSede.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboSede.Font = new Font("Segoe UI", 9.5F);
            this.cboSede.Location = new Point(275, 18);
            this.cboSede.Size = new Size(180, 25);
            this.cboSede.SelectedIndexChanged += new EventHandler(this.cboSede_SelectedIndexChanged);

            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblBuscar.Location = new Point(475, 21);
            this.lblBuscar.Text = "Buscar:";

            this.txtBuscar.Font = new Font("Segoe UI", 9.5F);
            this.txtBuscar.Location = new Point(530, 18);
            this.txtBuscar.Size = new Size(180, 25);
            this.txtBuscar.TextChanged += new EventHandler(this.txtBuscar_TextChanged);

            this.btnRefrescar.BackColor = Color.FromArgb(240, 242, 245);
            this.btnRefrescar.FlatStyle = FlatStyle.Flat;
            this.btnRefrescar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnRefrescar.Location = new Point(722, 17);
            this.btnRefrescar.Size = new Size(95, 27);
            this.btnRefrescar.Text = "Actualizar";
            this.btnRefrescar.Click += new EventHandler(this.btnRefrescar_Click);

            this.pnlSuperior.Controls.Add(this.lblTitulo);
            this.pnlSuperior.Controls.Add(this.lblSede);
            this.pnlSuperior.Controls.Add(this.cboSede);
            this.pnlSuperior.Controls.Add(this.lblBuscar);
            this.pnlSuperior.Controls.Add(this.txtBuscar);
            this.pnlSuperior.Controls.Add(this.btnRefrescar);

            // splitPrincipal
            this.splitPrincipal.Dock = DockStyle.Fill;
            this.splitPrincipal.SplitterDistance = 360;

            // grpRegistro
            this.grpRegistro.Dock = DockStyle.Fill;
            this.grpRegistro.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.grpRegistro.Padding = new Padding(14);
            this.grpRegistro.Text = "Registrar Merma";

            this.lblInsumo.AutoSize = true;
            this.lblInsumo.Font = new Font("Segoe UI", 9.5F);
            this.lblInsumo.Location = new Point(18, 36);
            this.lblInsumo.Text = "Insumo:";

            this.cboInsumo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboInsumo.Font = new Font("Segoe UI", 9.5F);
            this.cboInsumo.Location = new Point(18, 60);
            this.cboInsumo.Size = new Size(310, 25);
            this.cboInsumo.SelectedIndexChanged += new EventHandler(this.cboInsumo_SelectedIndexChanged);

            this.lblStockActual.AutoSize = true;
            this.lblStockActual.Font = new Font("Segoe UI", 9.5F);
            this.lblStockActual.Location = new Point(18, 98);
            this.lblStockActual.Text = "Stock disponible:";

            this.lblStockValor.AutoSize = true;
            this.lblStockValor.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblStockValor.Location = new Point(135, 98);
            this.lblStockValor.Text = "0";

            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new Font("Segoe UI", 9.5F);
            this.lblCantidad.Location = new Point(18, 132);
            this.lblCantidad.Text = "Cantidad a mermar:";

            this.nudCantidad.DecimalPlaces = 3;
            this.nudCantidad.Font = new Font("Segoe UI", 9.5F);
            this.nudCantidad.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
            this.nudCantidad.Location = new Point(18, 156);
            this.nudCantidad.Maximum = new decimal(new int[] { 999999, 0, 0, 196608 });
            this.nudCantidad.Size = new Size(150, 25);

            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Font = new Font("Segoe UI", 9.5F);
            this.lblMotivo.Location = new Point(18, 194);
            this.lblMotivo.Text = "Motivo:";

            this.cboMotivo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboMotivo.Font = new Font("Segoe UI", 9.5F);
            this.cboMotivo.Location = new Point(18, 218);
            this.cboMotivo.Size = new Size(310, 25);

            this.lblComentario.AutoSize = true;
            this.lblComentario.Font = new Font("Segoe UI", 9.5F);
            this.lblComentario.Location = new Point(18, 256);
            this.lblComentario.Text = "Comentario (opcional):";

            this.txtComentario.Font = new Font("Segoe UI", 9.5F);
            this.txtComentario.Location = new Point(18, 280);
            this.txtComentario.Multiline = true;
            this.txtComentario.Size = new Size(310, 72);

            this.btnRegistrar.BackColor = Color.FromArgb(220, 53, 69);
            this.btnRegistrar.FlatStyle = FlatStyle.Flat;
            this.btnRegistrar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnRegistrar.ForeColor = Color.White;
            this.btnRegistrar.Location = new Point(18, 368);
            this.btnRegistrar.Size = new Size(195, 36);
            this.btnRegistrar.Text = "Registrar Merma";
            this.btnRegistrar.Click += new EventHandler(this.btnRegistrar_Click);

            this.btnLimpiar.BackColor = Color.FromArgb(240, 242, 245);
            this.btnLimpiar.FlatStyle = FlatStyle.Flat;
            this.btnLimpiar.Font = new Font("Segoe UI", 9.5F);
            this.btnLimpiar.Location = new Point(223, 368);
            this.btnLimpiar.Size = new Size(105, 36);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);

            this.grpRegistro.Controls.Add(this.lblInsumo);
            this.grpRegistro.Controls.Add(this.cboInsumo);
            this.grpRegistro.Controls.Add(this.lblStockActual);
            this.grpRegistro.Controls.Add(this.lblStockValor);
            this.grpRegistro.Controls.Add(this.lblCantidad);
            this.grpRegistro.Controls.Add(this.nudCantidad);
            this.grpRegistro.Controls.Add(this.lblMotivo);
            this.grpRegistro.Controls.Add(this.cboMotivo);
            this.grpRegistro.Controls.Add(this.lblComentario);
            this.grpRegistro.Controls.Add(this.txtComentario);
            this.grpRegistro.Controls.Add(this.btnRegistrar);
            this.grpRegistro.Controls.Add(this.btnLimpiar);

            this.splitPrincipal.Panel1.Controls.Add(this.grpRegistro);

            // grpHistorial
            this.grpHistorial.Dock = DockStyle.Fill;
            this.grpHistorial.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.grpHistorial.Padding = new Padding(12);
            this.grpHistorial.Text = "Historial de Mermas";

            this.dgvMermas.Dock = DockStyle.Fill;
            this.grpHistorial.Controls.Add(this.dgvMermas);
            this.splitPrincipal.Panel2.Controls.Add(this.grpHistorial);

            this.Controls.Add(this.splitPrincipal);
            this.Controls.Add(this.pnlSuperior);

            // FrmMerma
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.ClientSize = new Size(1050, 690);
            this.Font = new Font("Segoe UI", 10F);
            this.Load += new EventHandler(this.FrmMerma_Load);

            this.pnlSuperior.ResumeLayout(false);
            this.pnlSuperior.PerformLayout();
            this.splitPrincipal.Panel1.ResumeLayout(false);
            this.splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).EndInit();
            this.splitPrincipal.ResumeLayout(false);
            this.grpRegistro.ResumeLayout(false);
            this.grpRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.grpHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMermas)).EndInit();
            this.ResumeLayout(false);
        }
    }
}