namespace RESTAURANTEFINAL
{
    partial class FrmProveedorOrdenCompra
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabPrincipal;
        private System.Windows.Forms.TabPage tabOrdenes;
        private System.Windows.Forms.TabPage tabProveedores;

        // Pestaña Órdenes de Compra
        private System.Windows.Forms.Label lblSedeOrden;
        private System.Windows.Forms.ComboBox cboSedeOrden;
        private System.Windows.Forms.Label lblProveedorOrden;
        private System.Windows.Forms.ComboBox cboProveedorOrden;
        private System.Windows.Forms.Label lblComentarioOrden;
        private System.Windows.Forms.TextBox txtComentarioOrden;
        private System.Windows.Forms.Button btnSugerirStockBajo;
        private System.Windows.Forms.Button btnCrearOrden;
        private System.Windows.Forms.DataGridView dgvDetalleOrden;
        private System.Windows.Forms.Label lblTotalOrden;

        private System.Windows.Forms.Label lblFiltroEstado;
        private System.Windows.Forms.ComboBox cboFiltroEstado;
        private System.Windows.Forms.Button btnRefrescarOrdenes;
        private System.Windows.Forms.Button btnMarcarRecibida;
        private System.Windows.Forms.DataGridView dgvOrdenes;
        private System.Windows.Forms.DataGridView dgvItemsOrdenGuardada;

        // Pestaña Proveedores
        private System.Windows.Forms.Label lblIdProveedor;
        private System.Windows.Forms.TextBox txtIdProveedor;
        private System.Windows.Forms.Label lblNomProveedor;
        private System.Windows.Forms.TextBox txtNomProveedor;
        private System.Windows.Forms.Label lblDirProveedor;
        private System.Windows.Forms.TextBox txtDirProveedor;
        private System.Windows.Forms.Label lblTelProveedor;
        private System.Windows.Forms.TextBox txtTelProveedor;
        private System.Windows.Forms.Label lblEmailProveedor;
        private System.Windows.Forms.TextBox txtEmailProveedor;
        private System.Windows.Forms.Button btnNuevoProveedor;
        private System.Windows.Forms.Button btnGuardarProveedor;
        private System.Windows.Forms.Button btnEliminarProveedor;
        private System.Windows.Forms.DataGridView dgvProveedores;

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
            this.tabPrincipal = new System.Windows.Forms.TabControl();
            this.tabOrdenes = new System.Windows.Forms.TabPage();
            this.tabProveedores = new System.Windows.Forms.TabPage();

            this.lblSedeOrden = new System.Windows.Forms.Label();
            this.cboSedeOrden = new System.Windows.Forms.ComboBox();
            this.lblProveedorOrden = new System.Windows.Forms.Label();
            this.cboProveedorOrden = new System.Windows.Forms.ComboBox();
            this.lblComentarioOrden = new System.Windows.Forms.Label();
            this.txtComentarioOrden = new System.Windows.Forms.TextBox();
            this.btnSugerirStockBajo = new System.Windows.Forms.Button();
            this.btnCrearOrden = new System.Windows.Forms.Button();
            this.dgvDetalleOrden = new System.Windows.Forms.DataGridView();
            this.lblTotalOrden = new System.Windows.Forms.Label();
            this.lblFiltroEstado = new System.Windows.Forms.Label();
            this.cboFiltroEstado = new System.Windows.Forms.ComboBox();
            this.btnRefrescarOrdenes = new System.Windows.Forms.Button();
            this.btnMarcarRecibida = new System.Windows.Forms.Button();
            this.dgvOrdenes = new System.Windows.Forms.DataGridView();
            this.dgvItemsOrdenGuardada = new System.Windows.Forms.DataGridView();

            this.lblIdProveedor = new System.Windows.Forms.Label();
            this.txtIdProveedor = new System.Windows.Forms.TextBox();
            this.lblNomProveedor = new System.Windows.Forms.Label();
            this.txtNomProveedor = new System.Windows.Forms.TextBox();
            this.lblDirProveedor = new System.Windows.Forms.Label();
            this.txtDirProveedor = new System.Windows.Forms.TextBox();
            this.lblTelProveedor = new System.Windows.Forms.Label();
            this.txtTelProveedor = new System.Windows.Forms.TextBox();
            this.lblEmailProveedor = new System.Windows.Forms.Label();
            this.txtEmailProveedor = new System.Windows.Forms.TextBox();
            this.btnNuevoProveedor = new System.Windows.Forms.Button();
            this.btnGuardarProveedor = new System.Windows.Forms.Button();
            this.btnEliminarProveedor = new System.Windows.Forms.Button();
            this.dgvProveedores = new System.Windows.Forms.DataGridView();

            this.tabPrincipal.SuspendLayout();
            this.tabOrdenes.SuspendLayout();
            this.tabProveedores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleOrden)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsOrdenGuardada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProveedores)).BeginInit();
            this.SuspendLayout();

            // tabPrincipal
            this.tabPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPrincipal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabPrincipal.Controls.Add(this.tabOrdenes);
            this.tabPrincipal.Controls.Add(this.tabProveedores);

            // tabOrdenes
            this.tabOrdenes.Text = "Órdenes de compra";
            this.tabOrdenes.Padding = new System.Windows.Forms.Padding(10);

            this.lblSedeOrden.Text = "Sede:";
            this.lblSedeOrden.Location = new System.Drawing.Point(16, 18);
            this.lblSedeOrden.Size = new System.Drawing.Size(55, 22);

            this.cboSedeOrden.Location = new System.Drawing.Point(75, 15);
            this.cboSedeOrden.Size = new System.Drawing.Size(185, 25);
            this.cboSedeOrden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblProveedorOrden.Text = "Proveedor:";
            this.lblProveedorOrden.Location = new System.Drawing.Point(275, 18);
            this.lblProveedorOrden.Size = new System.Drawing.Size(75, 22);

            this.cboProveedorOrden.Location = new System.Drawing.Point(355, 15);
            this.cboProveedorOrden.Size = new System.Drawing.Size(220, 25);
            this.cboProveedorOrden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblComentarioOrden.Text = "Observación:";
            this.lblComentarioOrden.Location = new System.Drawing.Point(590, 18);
            this.lblComentarioOrden.Size = new System.Drawing.Size(85, 22);

            this.txtComentarioOrden.Location = new System.Drawing.Point(678, 15);
            this.txtComentarioOrden.Size = new System.Drawing.Size(220, 25);

            this.btnSugerirStockBajo.Text = "Sugerir stock bajo";
            this.btnSugerirStockBajo.Location = new System.Drawing.Point(16, 48);
            this.btnSugerirStockBajo.Size = new System.Drawing.Size(165, 32);

            this.btnCrearOrden.Text = "Crear orden (Pendiente)";
            this.btnCrearOrden.Location = new System.Drawing.Point(190, 48);
            this.btnCrearOrden.Size = new System.Drawing.Size(185, 32);

            this.lblTotalOrden.Text = "Total estimado: S/ 0.00";
            this.lblTotalOrden.Location = new System.Drawing.Point(710, 54);
            this.lblTotalOrden.Size = new System.Drawing.Size(190, 22);
            this.lblTotalOrden.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

            this.dgvDetalleOrden.Location = new System.Drawing.Point(16, 88);
            this.dgvDetalleOrden.Size = new System.Drawing.Size(882, 165);
            this.dgvDetalleOrden.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalleOrden.AllowUserToAddRows = false;

            this.lblFiltroEstado.Text = "Estado:";
            this.lblFiltroEstado.Location = new System.Drawing.Point(16, 266);
            this.lblFiltroEstado.Size = new System.Drawing.Size(55, 22);

            this.cboFiltroEstado.Location = new System.Drawing.Point(75, 263);
            this.cboFiltroEstado.Size = new System.Drawing.Size(140, 25);
            this.cboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnRefrescarOrdenes.Text = "Actualizar lista";
            this.btnRefrescarOrdenes.Location = new System.Drawing.Point(225, 261);
            this.btnRefrescarOrdenes.Size = new System.Drawing.Size(130, 30);

            this.btnMarcarRecibida.Text = "Marcar Recibida (Sumar stock)";
            this.btnMarcarRecibida.Location = new System.Drawing.Point(365, 261);
            this.btnMarcarRecibida.Size = new System.Drawing.Size(230, 30);

            this.dgvOrdenes.Location = new System.Drawing.Point(16, 300);
            this.dgvOrdenes.Size = new System.Drawing.Size(540, 200);
            this.dgvOrdenes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrdenes.ReadOnly = true;
            this.dgvOrdenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrdenes.MultiSelect = false;
            this.dgvOrdenes.AllowUserToAddRows = false;

            this.dgvItemsOrdenGuardada.Location = new System.Drawing.Point(568, 300);
            this.dgvItemsOrdenGuardada.Size = new System.Drawing.Size(330, 200);
            this.dgvItemsOrdenGuardada.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItemsOrdenGuardada.ReadOnly = true;
            this.dgvItemsOrdenGuardada.AllowUserToAddRows = false;

            this.tabOrdenes.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSedeOrden, this.cboSedeOrden, this.lblProveedorOrden, this.cboProveedorOrden,
                this.lblComentarioOrden, this.txtComentarioOrden, this.btnSugerirStockBajo, this.btnCrearOrden,
                this.lblTotalOrden, this.dgvDetalleOrden, this.lblFiltroEstado, this.cboFiltroEstado,
                this.btnRefrescarOrdenes, this.btnMarcarRecibida, this.dgvOrdenes, this.dgvItemsOrdenGuardada
            });

            // tabProveedores
            this.tabProveedores.Text = "Proveedores";
            this.tabProveedores.Padding = new System.Windows.Forms.Padding(10);

            this.lblIdProveedor.Text = "Código:";
            this.lblIdProveedor.Location = new System.Drawing.Point(16, 22);
            this.lblIdProveedor.Size = new System.Drawing.Size(85, 22);

            this.txtIdProveedor.Location = new System.Drawing.Point(110, 19);
            this.txtIdProveedor.Size = new System.Drawing.Size(140, 25);
            this.txtIdProveedor.ReadOnly = true;

            this.lblNomProveedor.Text = "Nombre:";
            this.lblNomProveedor.Location = new System.Drawing.Point(16, 58);
            this.lblNomProveedor.Size = new System.Drawing.Size(85, 22);

            this.txtNomProveedor.Location = new System.Drawing.Point(110, 55);
            this.txtNomProveedor.Size = new System.Drawing.Size(280, 25);

            this.lblDirProveedor.Text = "Dirección:";
            this.lblDirProveedor.Location = new System.Drawing.Point(16, 94);
            this.lblDirProveedor.Size = new System.Drawing.Size(85, 22);

            this.txtDirProveedor.Location = new System.Drawing.Point(110, 91);
            this.txtDirProveedor.Size = new System.Drawing.Size(280, 25);

            this.lblTelProveedor.Text = "Teléfono:";
            this.lblTelProveedor.Location = new System.Drawing.Point(16, 130);
            this.lblTelProveedor.Size = new System.Drawing.Size(85, 22);

            this.txtTelProveedor.Location = new System.Drawing.Point(110, 127);
            this.txtTelProveedor.Size = new System.Drawing.Size(180, 25);

            this.lblEmailProveedor.Text = "Correo:";
            this.lblEmailProveedor.Location = new System.Drawing.Point(16, 166);
            this.lblEmailProveedor.Size = new System.Drawing.Size(85, 22);

            this.txtEmailProveedor.Location = new System.Drawing.Point(110, 163);
            this.txtEmailProveedor.Size = new System.Drawing.Size(280, 25);

            this.btnNuevoProveedor.Text = "Nuevo";
            this.btnNuevoProveedor.Location = new System.Drawing.Point(110, 205);
            this.btnNuevoProveedor.Size = new System.Drawing.Size(85, 32);

            this.btnGuardarProveedor.Text = "Guardar";
            this.btnGuardarProveedor.Location = new System.Drawing.Point(205, 205);
            this.btnGuardarProveedor.Size = new System.Drawing.Size(90, 32);

            this.btnEliminarProveedor.Text = "Eliminar";
            this.btnEliminarProveedor.Location = new System.Drawing.Point(305, 205);
            this.btnEliminarProveedor.Size = new System.Drawing.Size(85, 32);

            this.dgvProveedores.Location = new System.Drawing.Point(415, 19);
            this.dgvProveedores.Size = new System.Drawing.Size(485, 480);
            this.dgvProveedores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProveedores.ReadOnly = true;
            this.dgvProveedores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProveedores.MultiSelect = false;
            this.dgvProveedores.AllowUserToAddRows = false;

            this.tabProveedores.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblIdProveedor, this.txtIdProveedor, this.lblNomProveedor, this.txtNomProveedor,
                this.lblDirProveedor, this.txtDirProveedor, this.lblTelProveedor, this.txtTelProveedor,
                this.lblEmailProveedor, this.txtEmailProveedor, this.btnNuevoProveedor, this.btnGuardarProveedor,
                this.btnEliminarProveedor, this.dgvProveedores
            });

            this.ClientSize = new System.Drawing.Size(925, 550);
            this.Controls.Add(this.tabPrincipal);
            this.Text = "Proveedores y órdenes de compra";

            this.tabPrincipal.ResumeLayout(false);
            this.tabOrdenes.ResumeLayout(false);
            this.tabOrdenes.PerformLayout();
            this.tabProveedores.ResumeLayout(false);
            this.tabProveedores.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleOrden)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsOrdenGuardada)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProveedores)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
