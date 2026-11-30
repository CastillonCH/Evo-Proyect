namespace RESTAURANTEFINAL
{
    partial class FrmReclamaciones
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
            this.dgvReclamos = new System.Windows.Forms.DataGridView();
            this.grpRespuesta = new System.Windows.Forms.GroupBox();
            this.lblSeleccion = new System.Windows.Forms.Label();
            this.txtRespuesta = new System.Windows.Forms.TextBox();
            this.btnResponder = new System.Windows.Forms.Button();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cboEstado = new System.Windows.Forms.ComboBox();
            this.lblSede = new System.Windows.Forms.Label();
            this.cboSede = new System.Windows.Forms.ComboBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblResumen = new System.Windows.Forms.Label();
            this.pnlRegistro = new System.Windows.Forms.Panel();
            this.grpRegistro = new System.Windows.Forms.GroupBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lblVenta = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.rbReclamo = new System.Windows.Forms.RadioButton();
            this.rbQueja = new System.Windows.Forms.RadioButton();
            this.lblProducto = new System.Windows.Forms.Label();
            this.cboProducto = new System.Windows.Forms.ComboBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblDocumento = new System.Windows.Forms.Label();
            this.txtDocumento = new System.Windows.Forms.TextBox();
            this.lblContacto = new System.Windows.Forms.Label();
            this.txtContacto = new System.Windows.Forms.TextBox();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.txtDetalle = new System.Windows.Forms.TextBox();
            this.lblPedido = new System.Windows.Forms.Label();
            this.txtPedido = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReclamos)).BeginInit();
            this.grpRespuesta.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlRegistro.SuspendLayout();
            this.grpRegistro.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvReclamos
            // 
            this.dgvReclamos.AllowUserToAddRows = false;
            this.dgvReclamos.AllowUserToDeleteRows = false;
            this.dgvReclamos.BackgroundColor = System.Drawing.Color.White;
            this.dgvReclamos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReclamos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReclamos.Location = new System.Drawing.Point(400, 52);
            this.dgvReclamos.Name = "dgvReclamos";
            this.dgvReclamos.ReadOnly = true;
            this.dgvReclamos.RowHeadersVisible = false;
            this.dgvReclamos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReclamos.Size = new System.Drawing.Size(650, 408);
            this.dgvReclamos.TabIndex = 2;
            this.dgvReclamos.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvReclamos_DataBindingComplete);
            this.dgvReclamos.SelectionChanged += new System.EventHandler(this.dgvReclamos_SelectionChanged);
            // 
            // grpRespuesta
            // 
            this.grpRespuesta.Controls.Add(this.lblSeleccion);
            this.grpRespuesta.Controls.Add(this.txtRespuesta);
            this.grpRespuesta.Controls.Add(this.btnResponder);
            this.grpRespuesta.BackColor = System.Drawing.Color.White;
            this.grpRespuesta.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpRespuesta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRespuesta.Location = new System.Drawing.Point(400, 460);
            this.grpRespuesta.Name = "grpRespuesta";
            this.grpRespuesta.Padding = new System.Windows.Forms.Padding(8);
            this.grpRespuesta.Size = new System.Drawing.Size(650, 230);
            this.grpRespuesta.TabIndex = 3;
            this.grpRespuesta.TabStop = false;
            this.grpRespuesta.Text = "Respuesta del establecimiento";
            // 
            // lblSeleccion
            // 
            this.lblSeleccion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeleccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.lblSeleccion.Location = new System.Drawing.Point(12, 26);
            this.lblSeleccion.Name = "lblSeleccion";
            this.lblSeleccion.Size = new System.Drawing.Size(626, 104);
            this.lblSeleccion.Text = "Seleccione un reclamo de la lista.";
            this.lblSeleccion.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            // 
            // txtRespuesta
            // 
            this.txtRespuesta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRespuesta.Location = new System.Drawing.Point(12, 134);
            this.txtRespuesta.Name = "txtRespuesta";
            this.txtRespuesta.Multiline = true;
            this.txtRespuesta.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRespuesta.MaxLength = 500;
            this.txtRespuesta.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtRespuesta.Size = new System.Drawing.Size(470, 84);
            this.txtRespuesta.TabIndex = 0;
            // 
            // btnResponder
            // 
            this.btnResponder.FlatAppearance.BorderSize = 0;
            this.btnResponder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnResponder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResponder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResponder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResponder.ForeColor = System.Drawing.Color.White;
            this.btnResponder.Location = new System.Drawing.Point(494, 134);
            this.btnResponder.Name = "btnResponder";
            this.btnResponder.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnResponder.Size = new System.Drawing.Size(144, 84);
            this.btnResponder.TabIndex = 1;
            this.btnResponder.Text = "Marcar como\natendido  ✔";
            this.btnResponder.UseVisualStyleBackColor = false;
            this.btnResponder.Click += new System.EventHandler(this.btnResponder_Click);
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.Controls.Add(this.lblEstado);
            this.pnlFiltros.Controls.Add(this.cboEstado);
            this.pnlFiltros.Controls.Add(this.lblSede);
            this.pnlFiltros.Controls.Add(this.cboSede);
            this.pnlFiltros.Controls.Add(this.btnActualizar);
            this.pnlFiltros.Controls.Add(this.lblResumen);
            this.pnlFiltros.BackColor = System.Drawing.Color.White;
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(400, 0);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(650, 52);
            this.pnlFiltros.TabIndex = 1;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(12, 15);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Text = "Estado";
            // 
            // cboEstado
            // 
            this.cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEstado.FormattingEnabled = true;
            this.cboEstado.Location = new System.Drawing.Point(70, 11);
            this.cboEstado.Name = "cboEstado";
            this.cboEstado.Size = new System.Drawing.Size(120, 31);
            this.cboEstado.TabIndex = 0;
            this.cboEstado.SelectedIndexChanged += new System.EventHandler(this.Filtros_SelectedIndexChanged);
            // 
            // lblSede
            // 
            this.lblSede.AutoSize = true;
            this.lblSede.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSede.Location = new System.Drawing.Point(204, 15);
            this.lblSede.Name = "lblSede";
            this.lblSede.Text = "Sede";
            // 
            // cboSede
            // 
            this.cboSede.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSede.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSede.FormattingEnabled = true;
            this.cboSede.Location = new System.Drawing.Point(248, 11);
            this.cboSede.Name = "cboSede";
            this.cboSede.Size = new System.Drawing.Size(170, 31);
            this.cboSede.TabIndex = 1;
            this.cboSede.SelectedIndexChanged += new System.EventHandler(this.Filtros_SelectedIndexChanged);
            // 
            // btnActualizar
            // 
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Location = new System.Drawing.Point(428, 10);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(100, 32);
            this.btnActualizar.TabIndex = 2;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // lblResumen
            // 
            this.lblResumen.AutoSize = true;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.lblResumen.Location = new System.Drawing.Point(536, 15);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Text = "";
            // 
            // pnlRegistro
            // 
            this.pnlRegistro.Controls.Add(this.grpRegistro);
            this.pnlRegistro.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlRegistro.Location = new System.Drawing.Point(0, 0);
            this.pnlRegistro.Name = "pnlRegistro";
            this.pnlRegistro.Padding = new System.Windows.Forms.Padding(8);
            this.pnlRegistro.Size = new System.Drawing.Size(400, 690);
            this.pnlRegistro.TabIndex = 0;
            // 
            // grpRegistro
            // 
            this.grpRegistro.Controls.Add(this.lblCodigo);
            this.grpRegistro.Controls.Add(this.txtCodigo);
            this.grpRegistro.Controls.Add(this.btnBuscar);
            this.grpRegistro.Controls.Add(this.lblVenta);
            this.grpRegistro.Controls.Add(this.lblTipo);
            this.grpRegistro.Controls.Add(this.rbReclamo);
            this.grpRegistro.Controls.Add(this.rbQueja);
            this.grpRegistro.Controls.Add(this.lblProducto);
            this.grpRegistro.Controls.Add(this.cboProducto);
            this.grpRegistro.Controls.Add(this.lblNombre);
            this.grpRegistro.Controls.Add(this.txtNombre);
            this.grpRegistro.Controls.Add(this.lblDocumento);
            this.grpRegistro.Controls.Add(this.txtDocumento);
            this.grpRegistro.Controls.Add(this.lblContacto);
            this.grpRegistro.Controls.Add(this.txtContacto);
            this.grpRegistro.Controls.Add(this.lblDetalle);
            this.grpRegistro.Controls.Add(this.txtDetalle);
            this.grpRegistro.Controls.Add(this.lblPedido);
            this.grpRegistro.Controls.Add(this.txtPedido);
            this.grpRegistro.Controls.Add(this.btnRegistrar);
            this.grpRegistro.Controls.Add(this.btnLimpiar);
            this.grpRegistro.BackColor = System.Drawing.Color.White;
            this.grpRegistro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRegistro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRegistro.Location = new System.Drawing.Point(8, 8);
            this.grpRegistro.Name = "grpRegistro";
            this.grpRegistro.Size = new System.Drawing.Size(384, 674);
            this.grpRegistro.TabIndex = 0;
            this.grpRegistro.TabStop = false;
            this.grpRegistro.Text = "Nueva hoja de reclamación";
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.Location = new System.Drawing.Point(12, 30);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Text = "N° de venta o de pedido (figura en el comprobante)";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodigo.Location = new System.Drawing.Point(12, 54);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.MaxLength = 20;
            this.txtCodigo.Size = new System.Drawing.Size(226, 30);
            this.txtCodigo.TabIndex = 0;
            // 
            // btnBuscar
            // 
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(246, 53);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(126, 32);
            this.btnBuscar.TabIndex = 1;
            this.btnBuscar.Text = "Buscar venta";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lblVenta
            // 
            this.lblVenta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.lblVenta.Location = new System.Drawing.Point(12, 92);
            this.lblVenta.Name = "lblVenta";
            this.lblVenta.Size = new System.Drawing.Size(360, 62);
            this.lblVenta.Text = "Busque la venta para registrar el reclamo.";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo.Location = new System.Drawing.Point(12, 162);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Text = "Tipo";
            // 
            // rbReclamo
            // 
            this.rbReclamo.AutoSize = true;
            this.rbReclamo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbReclamo.Location = new System.Drawing.Point(110, 160);
            this.rbReclamo.Name = "rbReclamo";
            this.rbReclamo.TabIndex = 2;
            this.rbReclamo.Checked = true;
            this.rbReclamo.TabStop = true;
            this.rbReclamo.Text = "Reclamo (producto o servicio)";
            this.rbReclamo.UseVisualStyleBackColor = true;
            this.rbReclamo.CheckedChanged += new System.EventHandler(this.rbTipo_CheckedChanged);
            // 
            // rbQueja
            // 
            this.rbQueja.AutoSize = true;
            this.rbQueja.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbQueja.Location = new System.Drawing.Point(110, 186);
            this.rbQueja.Name = "rbQueja";
            this.rbQueja.TabIndex = 3;
            this.rbQueja.Text = "Queja (atención recibida)";
            this.rbQueja.UseVisualStyleBackColor = true;
            this.rbQueja.CheckedChanged += new System.EventHandler(this.rbTipo_CheckedChanged);
            // 
            // lblProducto
            // 
            this.lblProducto.AutoSize = true;
            this.lblProducto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProducto.Location = new System.Drawing.Point(12, 222);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Text = "Producto";
            // 
            // cboProducto
            // 
            this.cboProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProducto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboProducto.FormattingEnabled = true;
            this.cboProducto.Location = new System.Drawing.Point(110, 218);
            this.cboProducto.Name = "cboProducto";
            this.cboProducto.Size = new System.Drawing.Size(262, 31);
            this.cboProducto.TabIndex = 4;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(12, 260);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "Consumidor";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(110, 256);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.MaxLength = 100;
            this.txtNombre.Size = new System.Drawing.Size(262, 30);
            this.txtNombre.TabIndex = 5;
            // 
            // lblDocumento
            // 
            this.lblDocumento.AutoSize = true;
            this.lblDocumento.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDocumento.Location = new System.Drawing.Point(12, 296);
            this.lblDocumento.Name = "lblDocumento";
            this.lblDocumento.Text = "DNI / CE";
            // 
            // txtDocumento
            // 
            this.txtDocumento.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDocumento.Location = new System.Drawing.Point(110, 292);
            this.txtDocumento.Name = "txtDocumento";
            this.txtDocumento.MaxLength = 12;
            this.txtDocumento.Size = new System.Drawing.Size(150, 30);
            this.txtDocumento.TabIndex = 6;
            // 
            // lblContacto
            // 
            this.lblContacto.AutoSize = true;
            this.lblContacto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContacto.Location = new System.Drawing.Point(12, 332);
            this.lblContacto.Name = "lblContacto";
            this.lblContacto.Text = "Teléf. / correo";
            // 
            // txtContacto
            // 
            this.txtContacto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContacto.Location = new System.Drawing.Point(110, 328);
            this.txtContacto.Name = "txtContacto";
            this.txtContacto.MaxLength = 100;
            this.txtContacto.Size = new System.Drawing.Size(262, 30);
            this.txtContacto.TabIndex = 7;
            // 
            // lblDetalle
            // 
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalle.Location = new System.Drawing.Point(12, 368);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Text = "Detalle de lo ocurrido";
            // 
            // txtDetalle
            // 
            this.txtDetalle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetalle.Location = new System.Drawing.Point(12, 392);
            this.txtDetalle.Name = "txtDetalle";
            this.txtDetalle.Multiline = true;
            this.txtDetalle.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetalle.MaxLength = 500;
            this.txtDetalle.Size = new System.Drawing.Size(360, 92);
            this.txtDetalle.TabIndex = 8;
            // 
            // lblPedido
            // 
            this.lblPedido.AutoSize = true;
            this.lblPedido.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPedido.Location = new System.Drawing.Point(12, 492);
            this.lblPedido.Name = "lblPedido";
            this.lblPedido.Text = "Pedido del consumidor (qué solicita)";
            // 
            // txtPedido
            // 
            this.txtPedido.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPedido.Location = new System.Drawing.Point(12, 516);
            this.txtPedido.Name = "txtPedido";
            this.txtPedido.Multiline = true;
            this.txtPedido.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPedido.MaxLength = 250;
            this.txtPedido.Size = new System.Drawing.Size(360, 62);
            this.txtPedido.TabIndex = 9;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(12, 590);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(230, 42);
            this.btnRegistrar.TabIndex = 10;
            this.btnRegistrar.Text = "Registrar hoja  ✔";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(250, 590);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(122, 42);
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // FrmReclamaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1050, 690);
            this.Controls.Add(this.dgvReclamos);
            this.Controls.Add(this.grpRespuesta);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlRegistro);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmReclamaciones";
            this.Text = "Libro de Reclamaciones";
            this.Load += new System.EventHandler(this.FrmReclamaciones_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReclamos)).EndInit();
            this.grpRespuesta.ResumeLayout(false);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlRegistro.ResumeLayout(false);
            this.grpRegistro.ResumeLayout(false);
            this.grpRegistro.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReclamos;
        private System.Windows.Forms.GroupBox grpRespuesta;
        private System.Windows.Forms.Label lblSeleccion;
        private System.Windows.Forms.TextBox txtRespuesta;
        private System.Windows.Forms.Button btnResponder;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Label lblSede;
        private System.Windows.Forms.ComboBox cboSede;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Panel pnlRegistro;
        private System.Windows.Forms.GroupBox grpRegistro;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblVenta;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.RadioButton rbReclamo;
        private System.Windows.Forms.RadioButton rbQueja;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cboProducto;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblDocumento;
        private System.Windows.Forms.TextBox txtDocumento;
        private System.Windows.Forms.Label lblContacto;
        private System.Windows.Forms.TextBox txtContacto;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.TextBox txtDetalle;
        private System.Windows.Forms.Label lblPedido;
        private System.Windows.Forms.TextBox txtPedido;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnLimpiar;
    }
}
