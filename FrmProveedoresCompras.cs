using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ENTIDADES;
using NEGOCIO;

namespace RESTAURANTEFINAL
{
    // Mantenimiento de proveedores y ciclo completo de órdenes de compra (sugerencia bajo mínimo + recepción que suma stock)
    public partial class FrmProveedoresCompras : Form
    {
        private readonly ServicioCompras _servicio;
        private readonly ENTIDAD_USUARIO _usuario;
        private readonly BindingList<ENTIDAD_DETALLE_ABASTECIMIENTO> _itemsOrden = new BindingList<ENTIDAD_DETALLE_ABASTECIMIENTO>();
        private bool _cargando;

        // Notifica a FrmPrincipal para refrescar el aviso rojo "⚠ X insumo(s) bajo el mínimo"
        public event Action StockActualizado;

        // Barra superior y KPIs
        private ComboBox _cboSede;
        private Button _btnTabOrdenes;
        private Button _btnTabProveedores;
        private Label _lblKpiPendientes;
        private Label _lblKpiBajoMinimo;
        private Label _lblKpiProveedores;

        // Vistas
        private Panel _pnlVistaOrdenes;
        private Panel _pnlVistaProveedores;

        // Controles Órdenes de Compra
        private ComboBox _cboFiltroEstado;
        private DataGridView _dgvOrdenes;
        private DataGridView _dgvDetalleOrden;
        private ComboBox _cboProveedorOrden;
        private ComboBox _cboInsumoManual;
        private NumericUpDown _nudCantManual;
        private NumericUpDown _nudPrecioManual;
        private DataGridView _dgvNuevaOrden;
        private TextBox _txtComentarioOrden;
        private Label _lblTotalOrden;

        // Controles Proveedores
        private TextBox _txtBuscarProv;
        private DataGridView _dgvProveedores;
        private TextBox _txtIdProv;
        private TextBox _txtNomProv;
        private TextBox _txtDirProv;
        private TextBox _txtTelProv;
        private TextBox _txtEmailProv;

        public FrmProveedoresCompras(ServicioCompras servicio, ENTIDAD_USUARIO usuario)
        {
            InitializeComponent();
            _servicio = servicio;
            _usuario = usuario;

            BackColor = Estilo.Fondo;
            Font = Estilo.Fuente;

            Construir_Interfaz();
            Load += FrmProveedoresCompras_Load;
        }

        private void Construir_Interfaz()
        {
            // ==================== BARRA SUPERIOR (Tabs + Sede + KPIs) ====================
            Panel pnlSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 132,
                BackColor = Estilo.Fondo,
                Padding = new Padding(14, 10, 14, 6)
            };

            Panel pnlBarra = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Estilo.Fondo };

            _btnTabOrdenes = new Button { Text = "Órdenes de Compra", Size = new Size(185, 34), Location = new Point(0, 0) };
            Estilo.Boton(_btnTabOrdenes, Estilo.Acento);
            _btnTabOrdenes.Click += (s, e) => Mostrar_Vista(true);

            _btnTabProveedores = new Button { Text = "Proveedores", Size = new Size(150, 34), Location = new Point(193, 0) };
            Estilo.Boton(_btnTabProveedores, Estilo.GrisOscuro);
            _btnTabProveedores.Click += (s, e) => Mostrar_Vista(false);

            Label lblSede = new Label { Text = "Sede:", AutoSize = true, Location = new Point(365, 7), Font = Estilo.FuenteNegrita, ForeColor = Estilo.Negro };
            _cboSede = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190, Location = new Point(415, 4), Font = Estilo.Fuente };
            _cboSede.SelectedIndexChanged += CboSede_SelectedIndexChanged;

            pnlBarra.Controls.AddRange(new Control[] { _btnTabOrdenes, _btnTabProveedores, lblSede, _cboSede });

            TableLayoutPanel pnlKpis = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 8, 0, 0)
            };
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            pnlKpis.Controls.Add(Crear_Tarjeta_Kpi("Órdenes pendientes", Estilo.Acento, out _lblKpiPendientes), 0, 0);
            pnlKpis.Controls.Add(Crear_Tarjeta_Kpi("Insumos bajo el mínimo", Estilo.Rojo, out _lblKpiBajoMinimo), 1, 0);
            pnlKpis.Controls.Add(Crear_Tarjeta_Kpi("Proveedores registrados", Estilo.Negro, out _lblKpiProveedores), 2, 0);

            pnlSuperior.Controls.Add(pnlKpis);
            pnlSuperior.Controls.Add(pnlBarra);

            // ==================== CONTENEDOR PRINCIPAL ====================
            Panel pnlCuerpo = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 4, 14, 12), BackColor = Estilo.Fondo };
            _pnlVistaOrdenes = Construir_Vista_Ordenes();
            _pnlVistaProveedores = Construir_Vista_Proveedores();
            _pnlVistaProveedores.Visible = false;

            pnlCuerpo.Controls.Add(_pnlVistaOrdenes);
            pnlCuerpo.Controls.Add(_pnlVistaProveedores);

            Controls.Add(pnlCuerpo);
            Controls.Add(pnlSuperior);
        }

        private Panel Construir_Vista_Ordenes()
        {
            SplitContainer split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 560,
                SplitterWidth = 10,
                BackColor = Estilo.Fondo
            };

            // ---------- IZQUIERDA: Listado de Órdenes + Detalle de orden seleccionada ----------
            SplitContainer splitIzq = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 320,
                SplitterWidth = 8,
                BackColor = Estilo.Fondo
            };

            Panel pnlListaOrdenes = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };

            FlowLayoutPanel pnlFiltros = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false };
            pnlFiltros.Controls.Add(new Label { Text = "Estado:", AutoSize = true, Margin = new Padding(0, 7, 4, 0), Font = Estilo.FuenteNegrita });

            _cboFiltroEstado = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120, Font = Estilo.Fuente, Margin = new Padding(0, 3, 10, 0) };
            _cboFiltroEstado.Items.AddRange(new object[] { "Todos", "Pendiente", "Recibida", "Anulada" });
            _cboFiltroEstado.SelectedIndex = 0;
            _cboFiltroEstado.SelectedIndexChanged += (s, e) => { if (!_cargando) Cargar_Ordenes(); };

            Button btnRecibir = new Button { Text = "Marcar Recibida (+Stock)", Size = new Size(195, 32) };
            Estilo.Boton(btnRecibir, Estilo.Acento);
            btnRecibir.Click += BtnRecibirOrden_Click;

            Button btnAnular = new Button { Text = "Anular", Size = new Size(80, 32), Margin = new Padding(6, 0, 0, 0) };
            Estilo.Boton(btnAnular, Estilo.GrisOscuro);
            btnAnular.Click += BtnAnularOrden_Click;

            pnlFiltros.Controls.AddRange(new Control[] { _cboFiltroEstado, btnRecibir, btnAnular });

            _dgvOrdenes = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(_dgvOrdenes);
            _dgvOrdenes.SelectionChanged += DgvOrdenes_SelectionChanged;
            _dgvOrdenes.CellFormatting += DgvOrdenes_CellFormatting;

            pnlListaOrdenes.Controls.Add(_dgvOrdenes);
            pnlListaOrdenes.Controls.Add(pnlFiltros);
            splitIzq.Panel1.Controls.Add(pnlListaOrdenes);

            // Detalle de la orden seleccionada
            Panel pnlDetalle = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
            Label lblDet = new Label { Text = "Detalle de la orden seleccionada", Dock = DockStyle.Top, Height = 26, Font = Estilo.FuenteNegrita, ForeColor = Estilo.Negro };
            _dgvDetalleOrden = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(_dgvDetalleOrden);
            pnlDetalle.Controls.Add(_dgvDetalleOrden);
            pnlDetalle.Controls.Add(lblDet);
            splitIzq.Panel2.Controls.Add(pnlDetalle);

            split.Panel1.Controls.Add(splitIzq);

            // ---------- DERECHA: Nueva Orden de Compra ----------
            Panel pnlDer = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };

            Label lblTitNueva = new Label
            {
                Text = "Nueva orden de compra",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Estilo.Negro,
                Dock = DockStyle.Top,
                Height = 28
            };

            // Selección de proveedor + botón de sugerencia automática
            TableLayoutPanel tblCab = new TableLayoutPanel { Dock = DockStyle.Top, Height = 76, ColumnCount = 2 };
            tblCab.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            tblCab.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tblCab.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            tblCab.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

            tblCab.Controls.Add(new Label { Text = "Proveedor:", Anchor = AnchorStyles.Left, AutoSize = true, Font = Estilo.FuenteNegrita }, 0, 0);
            _cboProveedorOrden = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = Estilo.Fuente };
            tblCab.Controls.Add(_cboProveedorOrden, 1, 0);

            Button btnSugerir = new Button { Text = "Sugerir insumos bajo el mínimo", Dock = DockStyle.Fill, Height = 32 };
            Estilo.Boton(btnSugerir, Estilo.Acento);
            btnSugerir.Click += (s, e) => Cargar_Sugeridos(false);
            tblCab.SetColumnSpan(btnSugerir, 2);
            tblCab.Controls.Add(btnSugerir, 0, 1);

            // Barra para agregar un insumo adicional manualmente
            Panel pnlManual = new Panel { Dock = DockStyle.Top, Height = 68, Padding = new Padding(0, 6, 0, 4) };
            Label lblAdd = new Label { Text = "Agregar insumo:", Location = new Point(0, 6), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Estilo.GrisOscuro };
            _cboInsumoManual = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(0, 28), Width = 175, Font = new Font("Segoe UI", 9.5f) };
            _cboInsumoManual.SelectedIndexChanged += CboInsumoManual_SelectedIndexChanged;

            _nudCantManual = new NumericUpDown { Location = new Point(182, 28), Width = 60, Minimum = 1, Maximum = 9999, Value = 10, Font = new Font("Segoe UI", 9.5f) };
            _nudPrecioManual = new NumericUpDown { Location = new Point(248, 28), Width = 78, DecimalPlaces = 2, Minimum = 0, Maximum = 99999, Font = new Font("Segoe UI", 9.5f) };

            Button btnAgregarManual = new Button { Text = "Agregar", Location = new Point(332, 26), Size = new Size(78, 28) };
            Estilo.Boton(btnAgregarManual, Estilo.GrisOscuro);
            btnAgregarManual.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnAgregarManual.Click += BtnAgregarManual_Click;

            pnlManual.Controls.AddRange(new Control[] { lblAdd, _cboInsumoManual, _nudCantManual, _nudPrecioManual, btnAgregarManual });

            // Grilla editable de ítems de la nueva orden
            _dgvNuevaOrden = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(_dgvNuevaOrden);
            _dgvNuevaOrden.ReadOnly = false;
            _dgvNuevaOrden.AutoGenerateColumns = false;
            _dgvNuevaOrden.DataSource = _itemsOrden;
            _dgvNuevaOrden.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nom_Insumo", HeaderText = "Insumo", ReadOnly = true, FillWeight = 34 });
            _dgvNuevaOrden.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Stock_Actual", HeaderText = "Stock", ReadOnly = true, FillWeight = 13, DefaultCellStyle = { Format = "#,0.##" } });
            _dgvNuevaOrden.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Stock_Minimo", HeaderText = "Mín.", ReadOnly = true, FillWeight = 11, DefaultCellStyle = { Format = "#,0.##" } });
            _dgvNuevaOrden.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cantidad", HeaderText = "Pedir", ReadOnly = false, FillWeight = 12 });
            _dgvNuevaOrden.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Precio_Unitario", HeaderText = "P. Unit.", ReadOnly = false, FillWeight = 15, DefaultCellStyle = { Format = "N2" } });
            _dgvNuevaOrden.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Subtotal", HeaderText = "Subtotal", ReadOnly = true, FillWeight = 15, DefaultCellStyle = { Format = "N2" } });
            _dgvNuevaOrden.CellEndEdit += (s, e) => { _dgvNuevaOrden.Refresh(); Actualizar_Total_Orden(); };
            _dgvNuevaOrden.DataError += (s, e) =>
            {
                MessageBox.Show("Ingrese un valor numérico válido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.ThrowException = false;
            };

            // Pie: comentario + total + botones
            Panel pnlPie = new Panel { Dock = DockStyle.Bottom, Height = 108, Padding = new Padding(0, 8, 0, 0) };
            Label lblCom = new Label { Text = "Comentario:", Location = new Point(0, 10), AutoSize = true };
            _txtComentarioOrden = new TextBox { Location = new Point(92, 7), Width = 315, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };

            _lblTotalOrden = new Label
            {
                Text = "TOTAL: S/ 0.00",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Estilo.Acento,
                Location = new Point(0, 38),
                AutoSize = true
            };

            Button btnQuitar = new Button { Text = "Quitar", Location = new Point(0, 70), Size = new Size(95, 34) };
            Estilo.Boton(btnQuitar, Estilo.GrisOscuro);
            btnQuitar.Click += (s, e) =>
            {
                if (_dgvNuevaOrden.CurrentRow != null && _dgvNuevaOrden.CurrentRow.DataBoundItem is ENTIDAD_DETALLE_ABASTECIMIENTO item)
                {
                    _itemsOrden.Remove(item);
                    Actualizar_Total_Orden();
                }
            };

            Button btnEmitir = new Button { Text = "Emitir orden de compra", Location = new Point(105, 70), Size = new Size(215, 34) };
            Estilo.Boton(btnEmitir, Estilo.Acento);
            btnEmitir.Click += BtnEmitirOrden_Click;

            pnlPie.Controls.AddRange(new Control[] { lblCom, _txtComentarioOrden, _lblTotalOrden, btnQuitar, btnEmitir });

            pnlDer.Controls.Add(_dgvNuevaOrden);
            pnlDer.Controls.Add(pnlPie);
            pnlDer.Controls.Add(pnlManual);
            pnlDer.Controls.Add(tblCab);
            pnlDer.Controls.Add(lblTitNueva);
            split.Panel2.Controls.Add(pnlDer);

            Panel contenedor = new Panel { Dock = DockStyle.Fill };
            contenedor.Controls.Add(split);
            return contenedor;
        }

        private Panel Construir_Vista_Proveedores()
        {
            SplitContainer split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 600,
                SplitterWidth = 10,
                BackColor = Estilo.Fondo
            };

            // ---------- IZQUIERDA: Listado de Proveedores ----------
            Panel pnlIzq = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
            FlowLayoutPanel pnlBus = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38 };
            pnlBus.Controls.Add(new Label { Text = "Buscar:", AutoSize = true, Margin = new Padding(0, 6, 6, 0), Font = Estilo.FuenteNegrita });
            _txtBuscarProv = new TextBox { Width = 260, Font = Estilo.Fuente };
            _txtBuscarProv.TextChanged += (s, e) => Filtrar_Proveedores();
            pnlBus.Controls.Add(_txtBuscarProv);

            _dgvProveedores = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(_dgvProveedores);
            _dgvProveedores.SelectionChanged += DgvProveedores_SelectionChanged;

            pnlIzq.Controls.Add(_dgvProveedores);
            pnlIzq.Controls.Add(pnlBus);
            split.Panel1.Controls.Add(pnlIzq);

            // ---------- DERECHA: Mantenimiento de Proveedor ----------
            Panel pnlDer = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            Label lblTit = new Label
            {
                Text = "Mantenimiento de proveedor",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Estilo.Negro,
                Dock = DockStyle.Top,
                Height = 32
            };

            TableLayoutPanel tbl = new TableLayoutPanel { Dock = DockStyle.Top, Height = 215, ColumnCount = 2 };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Agregar_Campo(tbl, 0, "Código:", out _txtIdProv, true);
            Agregar_Campo(tbl, 1, "Proveedor *:", out _txtNomProv, false);
            Agregar_Campo(tbl, 2, "Dirección:", out _txtDirProv, false);
            Agregar_Campo(tbl, 3, "Teléfono:", out _txtTelProv, false);
            Agregar_Campo(tbl, 4, "Correo:", out _txtEmailProv, false);

            FlowLayoutPanel pnlAcc = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(0, 10, 0, 0) };
            Button btnNuevo = new Button { Text = "Nuevo", Size = new Size(90, 34) };
            Button btnGuardar = new Button { Text = "Guardar", Size = new Size(115, 34), Margin = new Padding(6, 0, 0, 0) };
            Button btnEliminar = new Button { Text = "Eliminar", Size = new Size(95, 34), Margin = new Padding(6, 0, 0, 0) };

            Estilo.Boton(btnNuevo, Estilo.GrisOscuro);
            Estilo.Boton(btnGuardar, Estilo.Acento);
            Estilo.Boton(btnEliminar, Estilo.Rojo);

            btnNuevo.Click += (s, e) => Limpiar_Formulario_Proveedor();
            btnGuardar.Click += BtnGuardarProveedor_Click;
            btnEliminar.Click += BtnEliminarProveedor_Click;

            pnlAcc.Controls.AddRange(new Control[] { btnNuevo, btnGuardar, btnEliminar });

            pnlDer.Controls.Add(pnlAcc);
            pnlDer.Controls.Add(tbl);
            pnlDer.Controls.Add(lblTit);
            split.Panel2.Controls.Add(pnlDer);

            Panel contenedor = new Panel { Dock = DockStyle.Fill };
            contenedor.Controls.Add(split);
            return contenedor;
        }

        // ==================== CARGA INICIAL Y NAVEGACIÓN ====================
        private void FrmProveedoresCompras_Load(object sender, EventArgs e)
        {
            try
            {
                _cargando = true;
                _cboSede.DataSource = _servicio.Cargar_Sedes();
                _cboSede.DisplayMember = "Nom_Sede";
                _cboSede.ValueMember = "ID_Sede";
                if (_usuario.ID_Sede != null)
                    _cboSede.SelectedValue = _usuario.ID_Sede;
                _cboSede.Enabled = _usuario.Perfil == "Administrador";

                _cboInsumoManual.DataSource = _servicio.Cargar_Insumos();
                _cboInsumoManual.DisplayMember = "Nombre";
                _cboInsumoManual.ValueMember = "ID_Insumo";
                _cargando = false;

                CboInsumoManual_SelectedIndexChanged(null, EventArgs.Empty);
                Cargar_Proveedores();
                Cargar_Ordenes();
                Cargar_Sugeridos(true);
                Actualizar_Kpis();
            }
            catch (Exception ex)
            {
                _cargando = false;
                MessageBox.Show("Error al cargar el módulo de compras: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string Sede_Seleccionada()
        {
            return _cboSede.SelectedValue as string;
        }

        private void CboSede_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            Cargar_Ordenes();
            Cargar_Sugeridos(true);
            Actualizar_Kpis();
        }

        private void Mostrar_Vista(bool ordenes)
        {
            _pnlVistaOrdenes.Visible = ordenes;
            _pnlVistaProveedores.Visible = !ordenes;
            Estilo.Boton(_btnTabOrdenes, ordenes ? Estilo.Acento : Estilo.GrisOscuro);
            Estilo.Boton(_btnTabProveedores, !ordenes ? Estilo.Acento : Estilo.GrisOscuro);
        }

        // ==================== ÓRDENES DE COMPRA ====================
        private void Cargar_Ordenes()
        {
            string estado = _cboFiltroEstado.SelectedItem != null ? _cboFiltroEstado.SelectedItem.ToString() : "Todos";
            DataTable dt = _servicio.Cargar_Ordenes(Sede_Seleccionada(), estado);
            _dgvOrdenes.DataSource = dt;

            if (_dgvOrdenes.Columns.Contains("ID_Abastecimiento")) _dgvOrdenes.Columns["ID_Abastecimiento"].HeaderText = "N° Orden";
            if (_dgvOrdenes.Columns.Contains("Fecha_Abastecimiento"))
            {
                _dgvOrdenes.Columns["Fecha_Abastecimiento"].HeaderText = "Emisión";
                _dgvOrdenes.Columns["Fecha_Abastecimiento"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (_dgvOrdenes.Columns.Contains("Fecha_Recepcion"))
            {
                _dgvOrdenes.Columns["Fecha_Recepcion"].HeaderText = "Recepción";
                _dgvOrdenes.Columns["Fecha_Recepcion"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (_dgvOrdenes.Columns.Contains("Items")) _dgvOrdenes.Columns["Items"].HeaderText = "Ítems";
            if (_dgvOrdenes.Columns.Contains("Total"))
            {
                _dgvOrdenes.Columns["Total"].HeaderText = "Total (S/)";
                _dgvOrdenes.Columns["Total"].DefaultCellStyle.Format = "N2";
            }
            if (_dgvOrdenes.Columns.Contains("Sede")) _dgvOrdenes.Columns["Sede"].Visible = false;

            if (_dgvOrdenes.Rows.Count == 0)
                _dgvDetalleOrden.DataSource = null;
        }

        private void DgvOrdenes_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvOrdenes.CurrentRow == null || !_dgvOrdenes.Columns.Contains("ID_Abastecimiento"))
                return;

            object val = _dgvOrdenes.CurrentRow.Cells["ID_Abastecimiento"].Value;
            if (val == null || val == DBNull.Value) return;

            try
            {
                _dgvDetalleOrden.DataSource = _servicio.Cargar_Detalle_Orden(val.ToString());
                if (_dgvDetalleOrden.Columns.Contains("ID_Insumo")) _dgvDetalleOrden.Columns["ID_Insumo"].HeaderText = "Código";
                if (_dgvDetalleOrden.Columns.Contains("Precio_Unitario"))
                {
                    _dgvDetalleOrden.Columns["Precio_Unitario"].HeaderText = "P. Unit.";
                    _dgvDetalleOrden.Columns["Precio_Unitario"].DefaultCellStyle.Format = "N2";
                }
                if (_dgvDetalleOrden.Columns.Contains("Subtotal")) _dgvDetalleOrden.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception)
            {
                _dgvDetalleOrden.DataSource = null;
            }
        }

        private void DgvOrdenes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_dgvOrdenes.Columns[e.ColumnIndex].Name == "Estado" && e.Value != null)
            {
                string est = e.Value.ToString();
                if (est == "Recibida")
                {
                    e.CellStyle.BackColor = Color.FromArgb(232, 245, 233);
                    e.CellStyle.ForeColor = Estilo.Verde;
                }
                else if (est == "Pendiente")
                {
                    e.CellStyle.BackColor = Color.FromArgb(255, 243, 224);
                    e.CellStyle.ForeColor = Color.FromArgb(230, 81, 0);
                }
                else if (est == "Anulada")
                {
                    e.CellStyle.BackColor = Estilo.RojoClaro;
                    e.CellStyle.ForeColor = Estilo.Rojo;
                }
                e.CellStyle.Font = Estilo.FuenteNegrita;
            }
        }

        private void Cargar_Sugeridos(bool silencioso)
        {
            _itemsOrden.Clear();
            List<ENTIDAD_DETALLE_ABASTECIMIENTO> sugeridos = _servicio.Sugerir_Insumos_Bajo_Minimo(Sede_Seleccionada());
            foreach (ENTIDAD_DETALLE_ABASTECIMIENTO item in sugeridos)
                _itemsOrden.Add(item);

            Actualizar_Total_Orden();

            if (!silencioso && sugeridos.Count == 0)
                MessageBox.Show("Todos los insumos de esta sede están por encima del stock mínimo.", "Sugerencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CboInsumoManual_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView insumo = _cboInsumoManual.SelectedItem as DataRowView;
            if (_cargando || insumo == null) return;
            decimal precio = insumo["Precio_Unitario"] == DBNull.Value ? 0m : Convert.ToDecimal(insumo["Precio_Unitario"]);
            _nudPrecioManual.Value = Math.Min(_nudPrecioManual.Maximum, Math.Max(_nudPrecioManual.Minimum, precio));
        }

        private void BtnAgregarManual_Click(object sender, EventArgs e)
        {
            DataRowView insumo = _cboInsumoManual.SelectedItem as DataRowView;
            if (insumo == null) return;

            string id = insumo["ID_Insumo"].ToString();
            ENTIDAD_DETALLE_ABASTECIMIENTO existente = _itemsOrden.FirstOrDefault(x => x.ID_Insumo == id);
            if (existente != null)
            {
                existente.Cantidad += (int)_nudCantManual.Value;
                existente.Precio_Unitario = _nudPrecioManual.Value;
                _dgvNuevaOrden.Refresh();
            }
            else
            {
                _itemsOrden.Add(new ENTIDAD_DETALLE_ABASTECIMIENTO
                {
                    ID_Insumo = id,
                    Nom_Insumo = insumo["Nombre"].ToString(),
                    Unidad = insumo["Unidad"].ToString(),
                    Cantidad = (int)_nudCantManual.Value,
                    Precio_Unitario = _nudPrecioManual.Value
                });
            }
            Actualizar_Total_Orden();
        }

        private void BtnEmitirOrden_Click(object sender, EventArgs e)
        {
            ENTIDAD_ABASTECIMIENTO orden = new ENTIDAD_ABASTECIMIENTO
            {
                ID_Sede = Sede_Seleccionada(),
                ID_Proveedor = _cboProveedorOrden.SelectedValue as string,
                Comentario = string.IsNullOrWhiteSpace(_txtComentarioOrden.Text) ? null : _txtComentarioOrden.Text.Trim(),
                Detalles = _itemsOrden.ToList()
            };

            try
            {
                _servicio.Crear_Orden_Compra(orden);
                MessageBox.Show("Orden de compra " + orden.ID_Abastecimiento + " emitida en estado Pendiente.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _itemsOrden.Clear();
                _txtComentarioOrden.Clear();
                Actualizar_Total_Orden();
                Cargar_Ordenes();
                Actualizar_Kpis();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRecibirOrden_Click(object sender, EventArgs e)
        {
            if (_dgvOrdenes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una orden de compra de la lista.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idOrden = _dgvOrdenes.CurrentRow.Cells["ID_Abastecimiento"].Value.ToString();
            string estado = _dgvOrdenes.CurrentRow.Cells["Estado"].Value.ToString();

            if (estado != "Pendiente")
            {
                MessageBox.Show("Solo se pueden recibir órdenes en estado Pendiente.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show(
                "¿Confirmar la llegada de la mercadería para la orden " + idOrden + "?\nEl stock del inventario se actualizará automáticamente.",
                "Recibir orden de compra", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                _servicio.Marcar_Recibida(idOrden);
                MessageBox.Show("Orden " + idOrden + " marcada como Recibida. El stock fue actualizado.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Cargar_Ordenes();
                Cargar_Sugeridos(true);
                Actualizar_Kpis();
                if (StockActualizado != null) StockActualizado();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAnularOrden_Click(object sender, EventArgs e)
        {
            if (_dgvOrdenes.CurrentRow == null) return;

            string idOrden = _dgvOrdenes.CurrentRow.Cells["ID_Abastecimiento"].Value.ToString();
            string estado = _dgvOrdenes.CurrentRow.Cells["Estado"].Value.ToString();
            if (estado != "Pendiente")
            {
                MessageBox.Show("Solo se pueden anular órdenes en estado Pendiente.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Anular la orden de compra " + idOrden + "?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                _servicio.Anular_Orden(idOrden);
                Cargar_Ordenes();
                Actualizar_Kpis();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Actualizar_Total_Orden()
        {
            decimal total = _itemsOrden.Sum(x => x.Subtotal);
            _lblTotalOrden.Text = "TOTAL: S/ " + total.ToString("N2");
        }

        // ==================== PROVEEDORES ====================
        private void Cargar_Proveedores()
        {
            DataTable dt = _servicio.Cargar_Proveedores();
            _dgvProveedores.DataSource = dt;

            if (_dgvProveedores.Columns.Contains("ID_Proveedor")) _dgvProveedores.Columns["ID_Proveedor"].HeaderText = "Código";
            if (_dgvProveedores.Columns.Contains("Nom_Proveedor")) _dgvProveedores.Columns["Nom_Proveedor"].HeaderText = "Proveedor";
            if (_dgvProveedores.Columns.Contains("Dir_Proveedor")) _dgvProveedores.Columns["Dir_Proveedor"].HeaderText = "Dirección";
            if (_dgvProveedores.Columns.Contains("Tel_Proveedor")) _dgvProveedores.Columns["Tel_Proveedor"].HeaderText = "Teléfono";
            if (_dgvProveedores.Columns.Contains("Email")) _dgvProveedores.Columns["Email"].HeaderText = "Correo";

            string seleccionado = _cboProveedorOrden.SelectedValue as string;
            _cboProveedorOrden.DataSource = dt.Copy();
            _cboProveedorOrden.DisplayMember = "Nom_Proveedor";
            _cboProveedorOrden.ValueMember = "ID_Proveedor";
            if (!string.IsNullOrEmpty(seleccionado))
                _cboProveedorOrden.SelectedValue = seleccionado;

            Filtrar_Proveedores();
        }

        private void Filtrar_Proveedores()
        {
            DataTable dt = _dgvProveedores.DataSource as DataTable;
            if (dt == null) return;
            string texto = (_txtBuscarProv.Text ?? "").Trim().Replace("'", "''");
            dt.DefaultView.RowFilter = string.IsNullOrEmpty(texto)
                ? ""
                : string.Format("ID_Proveedor LIKE '%{0}%' OR Nom_Proveedor LIKE '%{0}%' OR Tel_Proveedor LIKE '%{0}%' OR Email LIKE '%{0}%'", texto);
        }

        private void DgvProveedores_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvProveedores.CurrentRow == null || !_dgvProveedores.Columns.Contains("ID_Proveedor"))
                return;

            DataGridViewRow row = _dgvProveedores.CurrentRow;
            _txtIdProv.Text = Convert.ToString(row.Cells["ID_Proveedor"].Value);
            _txtNomProv.Text = Convert.ToString(row.Cells["Nom_Proveedor"].Value);
            _txtDirProv.Text = Convert.ToString(row.Cells["Dir_Proveedor"].Value);
            _txtTelProv.Text = Convert.ToString(row.Cells["Tel_Proveedor"].Value);
            _txtEmailProv.Text = Convert.ToString(row.Cells["Email"].Value);
        }

        private void BtnGuardarProveedor_Click(object sender, EventArgs e)
        {
            ENTIDAD_PROVEEDOR prov = new ENTIDAD_PROVEEDOR
            {
                ID_Proveedor = _txtIdProv.Text.Trim(),
                Nom_Proveedor = _txtNomProv.Text,
                Dir_Proveedor = _txtDirProv.Text,
                Tel_Proveedor = _txtTelProv.Text,
                Email = _txtEmailProv.Text
            };

            try
            {
                _servicio.Guardar_Proveedor(prov);
                MessageBox.Show("Proveedor " + prov.ID_Proveedor + " guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar_Formulario_Proveedor();
                Cargar_Proveedores();
                Actualizar_Kpis();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminarProveedor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtIdProv.Text))
            {
                MessageBox.Show("Seleccione un proveedor de la lista.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Eliminar al proveedor " + _txtNomProv.Text + "?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                _servicio.Eliminar_Proveedor(_txtIdProv.Text.Trim());
                Limpiar_Formulario_Proveedor();
                Cargar_Proveedores();
                Actualizar_Kpis();
                MessageBox.Show("Proveedor eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar_Formulario_Proveedor()
        {
            _txtIdProv.Clear();
            _txtNomProv.Clear();
            _txtDirProv.Clear();
            _txtTelProv.Clear();
            _txtEmailProv.Clear();
            _dgvProveedores.ClearSelection();
            _txtNomProv.Focus();
        }

        // ==================== KPIs Y HELPERS ====================
        private void Actualizar_Kpis()
        {
            try
            {
                DataTable pendientes = _servicio.Cargar_Ordenes(Sede_Seleccionada(), "Pendiente");
                _lblKpiPendientes.Text = pendientes.Rows.Count.ToString();
                _lblKpiBajoMinimo.Text = _servicio.Contar_Stock_Bajo(Sede_Seleccionada()).ToString();
                DataTable provs = _dgvProveedores.DataSource as DataTable;
                _lblKpiProveedores.Text = provs != null ? provs.Rows.Count.ToString() : "0";
            }
            catch (Exception)
            {
                // KPI informativo
            }
        }

        private static Panel Crear_Tarjeta_Kpi(string titulo, Color colorBarra, out Label lblValor)
        {
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 10, 0) };
            Panel barra = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = colorBarra };
            Label lblT = new Label { Text = titulo, ForeColor = Color.FromArgb(97, 97, 97), Font = new Font("Segoe UI", 9.5f), Location = new Point(16, 8), AutoSize = true };
            lblValor = new Label { Text = "0", ForeColor = Estilo.Negro, Font = new Font("Segoe UI", 18f, FontStyle.Bold), Location = new Point(14, 28), AutoSize = true };
            card.Controls.AddRange(new Control[] { lblValor, lblT, barra });
            return card;
        }

        private static void Agregar_Campo(TableLayoutPanel tbl, int fila, string etiqueta, out TextBox txt, bool soloLectura)
        {
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tbl.Controls.Add(new Label { Text = etiqueta, Anchor = AnchorStyles.Left, AutoSize = true, Font = Estilo.FuenteNegrita }, 0, fila);
            txt = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 6),
                ReadOnly = soloLectura,
                BackColor = soloLectura ? Color.FromArgb(240, 240, 240) : Color.White,
                Font = Estilo.Fuente
            };
            tbl.Controls.Add(txt, 1, fila);
        }
    }
}
