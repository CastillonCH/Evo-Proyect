namespace RESTAURANTEFINAL
{
    partial class FrmProveedorOrdenCompra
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
            this.lblTotalOrden = new System.Windows.Forms.Label();
            this.dgvDetalleOrden = new System.Windows.Forms.DataGridView();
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
            // 
            // tabPrincipal
            // 
            this.tabPrincipal.Controls.Add(this.tabOrdenes);
            this.tabPrincipal.Controls.Add(this.tabProveedores);
            this.tabPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tabPrincipal.Name = "tabPrincipal";
            this.tabPrincipal.SelectedIndex = 0;
            this.tabPrincipal.Size = new System.Drawing.Size(1050, 690);
            this.tabPrincipal.TabIndex = 0;
            // 
            // tabOrdenes
            // 
            this.tabOrdenes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabOrdenes.Controls.Add(this.lblSedeOrden);
            this.tabOrdenes.Controls.Add(this.cboSedeOrden);
            this.tabOrdenes.Controls.Add(this.lblProveedorOrden);
            this.tabOrdenes.Controls.Add(this.cboProveedorOrden);
            this.tabOrdenes.Controls.Add(this.lblComentarioOrden);
            this.tabOrdenes.Controls.Add(this.txtComentarioOrden);
            this.tabOrdenes.Controls.Add(this.btnSugerirStockBajo);
            this.tabOrdenes.Controls.Add(this.btnCrearOrden);
            this.tabOrdenes.Controls.Add(this.lblTotalOrden);
            this.tabOrdenes.Controls.Add(this.dgvDetalleOrden);
            this.tabOrdenes.Controls.Add(this.lblFiltroEstado);
            this.tabOrdenes.Controls.Add(this.cboFiltroEstado);
            this.tabOrdenes.Controls.Add(this.btnRefrescarOrdenes);
            this.tabOrdenes.Controls.Add(this.btnMarcarRecibida);
            this.tabOrdenes.Controls.Add(this.dgvOrdenes);
            this.tabOrdenes.Controls.Add(this.dgvItemsOrdenGuardada);
            this.tabOrdenes.Location = new System.Drawing.Point(4, 29);
            this.tabOrdenes.Name = "tabOrdenes";
            this.tabOrdenes.Padding = new System.Windows.Forms.Padding(10);
            this.tabOrdenes.Size = new System.Drawing.Size(1042, 657);
            this.tabOrdenes.TabIndex = 0;
            this.tabOrdenes.Text = "Órdenes de compra";
            // 
            // lblSedeOrden
            // 
            this.lblSedeOrden.AutoSize = true;
            this.lblSedeOrden.Location = new System.Drawing.Point(16, 19);
            this.lblSedeOrden.Name = "lblSedeOrden";
            this.lblSedeOrden.TabIndex = 0;
            this.lblSedeOrden.Text = "Sede";
            // 
            // cboSedeOrden
            // 
            this.cboSedeOrden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSedeOrden.FormattingEnabled = true;
            this.cboSedeOrden.Location = new System.Drawing.Point(70, 15);
            this.cboSedeOrden.Name = "cboSedeOrden";
            this.cboSedeOrden.Size = new System.Drawing.Size(200, 28);
            this.cboSedeOrden.TabIndex = 1;
            // 
            // lblProveedorOrden
            // 
            this.lblProveedorOrden.AutoSize = true;
            this.lblProveedorOrden.Location = new System.Drawing.Point(290, 19);
            this.lblProveedorOrden.Name = "lblProveedorOrden";
            this.lblProveedorOrden.TabIndex = 2;
            this.lblProveedorOrden.Text = "Proveedor";
            // 
            // cboProveedorOrden
            // 
            this.cboProveedorOrden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProveedorOrden.FormattingEnabled = true;
            this.cboProveedorOrden.Location = new System.Drawing.Point(375, 15);
            this.cboProveedorOrden.Name = "cboProveedorOrden";
            this.cboProveedorOrden.Size = new System.Drawing.Size(250, 28);
            this.cboProveedorOrden.TabIndex = 3;
            // 
            // lblComentarioOrden
            // 
            this.lblComentarioOrden.AutoSize = true;
            this.lblComentarioOrden.Location = new System.Drawing.Point(645, 19);
            this.lblComentarioOrden.Name = "lblComentarioOrden";
            this.lblComentarioOrden.TabIndex = 4;
            this.lblComentarioOrden.Text = "Observación";
            // 
            // txtComentarioOrden
            // 
            this.txtComentarioOrden.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtComentarioOrden.Location = new System.Drawing.Point(745, 16);
            this.txtComentarioOrden.Name = "txtComentarioOrden";
            this.txtComentarioOrden.Size = new System.Drawing.Size(281, 27);
            this.txtComentarioOrden.TabIndex = 5;
            // 
            // btnSugerirStockBajo
            // 
            this.btnSugerirStockBajo.Location = new System.Drawing.Point(16, 56);
            this.btnSugerirStockBajo.Name = "btnSugerirStockBajo";
            this.btnSugerirStockBajo.Size = new System.Drawing.Size(190, 38);
            this.btnSugerirStockBajo.TabIndex = 6;
            this.btnSugerirStockBajo.Text = "Sugerir stock bajo";
            this.btnSugerirStockBajo.UseVisualStyleBackColor = true;
            // 
            // btnCrearOrden
            // 
            this.btnCrearOrden.Location = new System.Drawing.Point(216, 56);
            this.btnCrearOrden.Name = "btnCrearOrden";
            this.btnCrearOrden.Size = new System.Drawing.Size(220, 38);
            this.btnCrearOrden.TabIndex = 7;
            this.btnCrearOrden.Text = "Crear orden (Pendiente)";
            this.btnCrearOrden.UseVisualStyleBackColor = true;
            // 
            // lblTotalOrden
            // 
            this.lblTotalOrden.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalOrden.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOrden.Location = new System.Drawing.Point(746, 62);
            this.lblTotalOrden.Name = "lblTotalOrden";
            this.lblTotalOrden.Size = new System.Drawing.Size(280, 26);
            this.lblTotalOrden.TabIndex = 8;
            this.lblTotalOrden.Text = "Total estimado: S/ 0.00";
            this.lblTotalOrden.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvDetalleOrden
            // 
            this.dgvDetalleOrden.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetalleOrden.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalleOrden.Location = new System.Drawing.Point(16, 104);
            this.dgvDetalleOrden.Name = "dgvDetalleOrden";
            this.dgvDetalleOrden.Size = new System.Drawing.Size(1010, 210);
            this.dgvDetalleOrden.TabIndex = 9;
            // 
            // lblFiltroEstado
            // 
            this.lblFiltroEstado.AutoSize = true;
            this.lblFiltroEstado.Location = new System.Drawing.Point(16, 335);
            this.lblFiltroEstado.Name = "lblFiltroEstado";
            this.lblFiltroEstado.TabIndex = 10;
            this.lblFiltroEstado.Text = "Estado";
            // 
            // cboFiltroEstado
            // 
            this.cboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiltroEstado.FormattingEnabled = true;
            this.cboFiltroEstado.Location = new System.Drawing.Point(80, 331);
            this.cboFiltroEstado.Name = "cboFiltroEstado";
            this.cboFiltroEstado.Size = new System.Drawing.Size(150, 28);
            this.cboFiltroEstado.TabIndex = 11;
            // 
            // btnRefrescarOrdenes
            // 
            this.btnRefrescarOrdenes.Location = new System.Drawing.Point(244, 327);
            this.btnRefrescarOrdenes.Name = "btnRefrescarOrdenes";
            this.btnRefrescarOrdenes.Size = new System.Drawing.Size(150, 38);
            this.btnRefrescarOrdenes.TabIndex = 12;
            this.btnRefrescarOrdenes.Text = "Actualizar lista";
            this.btnRefrescarOrdenes.UseVisualStyleBackColor = true;
            // 
            // btnMarcarRecibida
            // 
            this.btnMarcarRecibida.Location = new System.Drawing.Point(404, 327);
            this.btnMarcarRecibida.Name = "btnMarcarRecibida";
            this.btnMarcarRecibida.Size = new System.Drawing.Size(260, 38);
            this.btnMarcarRecibida.TabIndex = 13;
            this.btnMarcarRecibida.Text = "Marcar recibida (sumar stock)";
            this.btnMarcarRecibida.UseVisualStyleBackColor = true;
            // 
            // dgvOrdenes
            // 
            this.dgvOrdenes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvOrdenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrdenes.Location = new System.Drawing.Point(16, 375);
            this.dgvOrdenes.Name = "dgvOrdenes";
            this.dgvOrdenes.Size = new System.Drawing.Size(600, 265);
            this.dgvOrdenes.TabIndex = 14;
            // 
            // dgvItemsOrdenGuardada
            // 
            this.dgvItemsOrdenGuardada.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvItemsOrdenGuardada.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemsOrdenGuardada.Location = new System.Drawing.Point(626, 375);
            this.dgvItemsOrdenGuardada.Name = "dgvItemsOrdenGuardada";
            this.dgvItemsOrdenGuardada.Size = new System.Drawing.Size(400, 265);
            this.dgvItemsOrdenGuardada.TabIndex = 15;
            // 
            // tabProveedores
            // 
            this.tabProveedores.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tabProveedores.Controls.Add(this.lblIdProveedor);
            this.tabProveedores.Controls.Add(this.txtIdProveedor);
            this.tabProveedores.Controls.Add(this.lblNomProveedor);
            this.tabProveedores.Controls.Add(this.txtNomProveedor);
            this.tabProveedores.Controls.Add(this.lblDirProveedor);
            this.tabProveedores.Controls.Add(this.txtDirProveedor);
            this.tabProveedores.Controls.Add(this.lblTelProveedor);
            this.tabProveedores.Controls.Add(this.txtTelProveedor);
            this.tabProveedores.Controls.Add(this.lblEmailProveedor);
            this.tabProveedores.Controls.Add(this.txtEmailProveedor);
            this.tabProveedores.Controls.Add(this.btnNuevoProveedor);
            this.tabProveedores.Controls.Add(this.btnGuardarProveedor);
            this.tabProveedores.Controls.Add(this.btnEliminarProveedor);
            this.tabProveedores.Controls.Add(this.dgvProveedores);
            this.tabProveedores.Location = new System.Drawing.Point(4, 29);
            this.tabProveedores.Name = "tabProveedores";
            this.tabProveedores.Padding = new System.Windows.Forms.Padding(10);
            this.tabProveedores.Size = new System.Drawing.Size(1042, 657);
            this.tabProveedores.TabIndex = 1;
            this.tabProveedores.Text = "Proveedores";
            // 
            // lblIdProveedor
            // 
            this.lblIdProveedor.AutoSize = true;
            this.lblIdProveedor.Location = new System.Drawing.Point(16, 23);
            this.lblIdProveedor.Name = "lblIdProveedor";
            this.lblIdProveedor.TabIndex = 0;
            this.lblIdProveedor.Text = "Código";
            // 
            // txtIdProveedor
            // 
            this.txtIdProveedor.Location = new System.Drawing.Point(110, 20);
            this.txtIdProveedor.Name = "txtIdProveedor";
            this.txtIdProveedor.ReadOnly = true;
            this.txtIdProveedor.Size = new System.Drawing.Size(150, 27);
            this.txtIdProveedor.TabIndex = 1;
            // 
            // lblNomProveedor
            // 
            this.lblNomProveedor.AutoSize = true;
            this.lblNomProveedor.Location = new System.Drawing.Point(16, 63);
            this.lblNomProveedor.Name = "lblNomProveedor";
            this.lblNomProveedor.TabIndex = 2;
            this.lblNomProveedor.Text = "Nombre";
            // 
            // txtNomProveedor
            // 
            this.txtNomProveedor.Location = new System.Drawing.Point(110, 60);
            this.txtNomProveedor.Name = "txtNomProveedor";
            this.txtNomProveedor.Size = new System.Drawing.Size(300, 27);
            this.txtNomProveedor.TabIndex = 3;
            // 
            // lblDirProveedor
            // 
            this.lblDirProveedor.AutoSize = true;
            this.lblDirProveedor.Location = new System.Drawing.Point(16, 103);
            this.lblDirProveedor.Name = "lblDirProveedor";
            this.lblDirProveedor.TabIndex = 4;
            this.lblDirProveedor.Text = "Dirección";
            // 
            // txtDirProveedor
            // 
            this.txtDirProveedor.Location = new System.Drawing.Point(110, 100);
            this.txtDirProveedor.Name = "txtDirProveedor";
            this.txtDirProveedor.Size = new System.Drawing.Size(300, 27);
            this.txtDirProveedor.TabIndex = 5;
            // 
            // lblTelProveedor
            // 
            this.lblTelProveedor.AutoSize = true;
            this.lblTelProveedor.Location = new System.Drawing.Point(16, 143);
            this.lblTelProveedor.Name = "lblTelProveedor";
            this.lblTelProveedor.TabIndex = 6;
            this.lblTelProveedor.Text = "Teléfono";
            // 
            // txtTelProveedor
            // 
            this.txtTelProveedor.Location = new System.Drawing.Point(110, 140);
            this.txtTelProveedor.Name = "txtTelProveedor";
            this.txtTelProveedor.Size = new System.Drawing.Size(200, 27);
            this.txtTelProveedor.TabIndex = 7;
            // 
            // lblEmailProveedor
            // 
            this.lblEmailProveedor.AutoSize = true;
            this.lblEmailProveedor.Location = new System.Drawing.Point(16, 183);
            this.lblEmailProveedor.Name = "lblEmailProveedor";
            this.lblEmailProveedor.TabIndex = 8;
            this.lblEmailProveedor.Text = "Correo";
            // 
            // txtEmailProveedor
            // 
            this.txtEmailProveedor.Location = new System.Drawing.Point(110, 180);
            this.txtEmailProveedor.Name = "txtEmailProveedor";
            this.txtEmailProveedor.Size = new System.Drawing.Size(300, 27);
            this.txtEmailProveedor.TabIndex = 9;
            // 
            // btnNuevoProveedor
            // 
            this.btnNuevoProveedor.Location = new System.Drawing.Point(110, 228);
            this.btnNuevoProveedor.Name = "btnNuevoProveedor";
            this.btnNuevoProveedor.Size = new System.Drawing.Size(95, 38);
            this.btnNuevoProveedor.TabIndex = 10;
            this.btnNuevoProveedor.Text = "Nuevo";
            this.btnNuevoProveedor.UseVisualStyleBackColor = true;
            // 
            // btnGuardarProveedor
            // 
            this.btnGuardarProveedor.Location = new System.Drawing.Point(213, 228);
            this.btnGuardarProveedor.Name = "btnGuardarProveedor";
            this.btnGuardarProveedor.Size = new System.Drawing.Size(95, 38);
            this.btnGuardarProveedor.TabIndex = 11;
            this.btnGuardarProveedor.Text = "Guardar";
            this.btnGuardarProveedor.UseVisualStyleBackColor = true;
            // 
            // btnEliminarProveedor
            // 
            this.btnEliminarProveedor.Location = new System.Drawing.Point(316, 228);
            this.btnEliminarProveedor.Name = "btnEliminarProveedor";
            this.btnEliminarProveedor.Size = new System.Drawing.Size(95, 38);
            this.btnEliminarProveedor.TabIndex = 12;
            this.btnEliminarProveedor.Text = "Eliminar";
            this.btnEliminarProveedor.UseVisualStyleBackColor = true;
            // 
            // dgvProveedores
            // 
            this.dgvProveedores.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProveedores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProveedores.Location = new System.Drawing.Point(430, 16);
            this.dgvProveedores.Name = "dgvProveedores";
            this.dgvProveedores.Size = new System.Drawing.Size(596, 624);
            this.dgvProveedores.TabIndex = 13;
            // 
            // FrmProveedorOrdenCompra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1050, 690);
            this.Controls.Add(this.tabPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmProveedorOrdenCompra";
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

        #endregion

        private System.Windows.Forms.TabControl tabPrincipal;
        private System.Windows.Forms.TabPage tabOrdenes;
        private System.Windows.Forms.TabPage tabProveedores;
        private System.Windows.Forms.Label lblSedeOrden;
        private System.Windows.Forms.ComboBox cboSedeOrden;
        private System.Windows.Forms.Label lblProveedorOrden;
        private System.Windows.Forms.ComboBox cboProveedorOrden;
        private System.Windows.Forms.Label lblComentarioOrden;
        private System.Windows.Forms.TextBox txtComentarioOrden;
        private System.Windows.Forms.Button btnSugerirStockBajo;
        private System.Windows.Forms.Button btnCrearOrden;
        private System.Windows.Forms.Label lblTotalOrden;
        private System.Windows.Forms.DataGridView dgvDetalleOrden;
        private System.Windows.Forms.Label lblFiltroEstado;
        private System.Windows.Forms.ComboBox cboFiltroEstado;
        private System.Windows.Forms.Button btnRefrescarOrdenes;
        private System.Windows.Forms.Button btnMarcarRecibida;
        private System.Windows.Forms.DataGridView dgvOrdenes;
        private System.Windows.Forms.DataGridView dgvItemsOrdenGuardada;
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
    }
}
