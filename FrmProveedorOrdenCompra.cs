using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using ENTIDADES;
using NEGOCIO;

namespace RESTAURANTEFINAL
{
    public partial class FrmProveedorOrdenCompra : Form
    {
        private readonly ServicioProveedorOrdenCompra _servicio;
        private readonly ServicioInventario _servicioInventario;
        private readonly ENTIDAD_USUARIO _usuario;
        private DataTable _tablaBorradorOrden;

        public FrmProveedorOrdenCompra(
            ServicioProveedorOrdenCompra servicio,
            ServicioInventario servicioInventario,
            ENTIDAD_USUARIO usuario)
        {
            InitializeComponent();
            Aplicar_Estilo();
            _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
            _servicioInventario = servicioInventario ?? throw new ArgumentNullException(nameof(servicioInventario));
            _usuario = usuario;

            Inicializar_Borrador();
            Conectar_Eventos();
        }

        // Mismo estilo visual que el resto de pantallas del sistema
        private void Aplicar_Estilo()
        {
            Estilo.Grid(dgvDetalleOrden);
            Estilo.Grid(dgvOrdenes);
            Estilo.Grid(dgvItemsOrdenGuardada);
            Estilo.Grid(dgvProveedores);
            dgvDetalleOrden.ReadOnly = false;   // en el borrador se editan cantidad y precio

            Estilo.Boton(btnSugerirStockBajo, Estilo.Negro);
            Estilo.Boton(btnCrearOrden, Estilo.Acento);
            Estilo.Boton(btnRefrescarOrdenes, Estilo.Negro);
            Estilo.Boton(btnMarcarRecibida, Estilo.Verde);
            Estilo.Boton(btnNuevoProveedor, Estilo.GrisOscuro);
            Estilo.Boton(btnGuardarProveedor, Estilo.Acento);
            Estilo.Boton(btnEliminarProveedor, Estilo.Rojo);
        }

        private void Inicializar_Borrador()
        {
            _tablaBorradorOrden = new DataTable();
            _tablaBorradorOrden.Columns.Add("ID_Insumo", typeof(string));
            _tablaBorradorOrden.Columns.Add("Nom_Insumo", typeof(string));
            _tablaBorradorOrden.Columns.Add("Unidad", typeof(string));
            _tablaBorradorOrden.Columns.Add("Cant_Actual", typeof(int));
            _tablaBorradorOrden.Columns.Add("Stock_Minimo", typeof(int));
            _tablaBorradorOrden.Columns.Add("Cantidad", typeof(int));
            _tablaBorradorOrden.Columns.Add("Precio_Unitario", typeof(decimal));
            _tablaBorradorOrden.Columns.Add("Subtotal", typeof(decimal));

            dgvDetalleOrden.DataSource = _tablaBorradorOrden;
            Configurar_Columnas_Borrador();
        }

        private void Configurar_Columnas_Borrador()
        {
            if (dgvDetalleOrden.Columns["ID_Insumo"] != null)
                dgvDetalleOrden.Columns["ID_Insumo"].ReadOnly = true;
            if (dgvDetalleOrden.Columns["Nom_Insumo"] != null)
                dgvDetalleOrden.Columns["Nom_Insumo"].ReadOnly = true;
            if (dgvDetalleOrden.Columns["Unidad"] != null)
                dgvDetalleOrden.Columns["Unidad"].ReadOnly = true;
            if (dgvDetalleOrden.Columns["Cant_Actual"] != null)
                dgvDetalleOrden.Columns["Cant_Actual"].ReadOnly = true;
            if (dgvDetalleOrden.Columns["Stock_Minimo"] != null)
                dgvDetalleOrden.Columns["Stock_Minimo"].ReadOnly = true;
            if (dgvDetalleOrden.Columns["Subtotal"] != null)
                dgvDetalleOrden.Columns["Subtotal"].ReadOnly = true;
        }

        private void Conectar_Eventos()
        {
            this.Load += FrmProveedorOrdenCompra_Load;

            btnSugerirStockBajo.Click += btnSugerirStockBajo_Click;
            btnCrearOrden.Click += btnCrearOrden_Click;
            btnRefrescarOrdenes.Click += btnRefrescarOrdenes_Click;
            btnMarcarRecibida.Click += btnMarcarRecibida_Click;
            cboSedeOrden.SelectedIndexChanged += cboSedeOrden_SelectedIndexChanged;
            cboFiltroEstado.SelectedIndexChanged += cboFiltroEstado_SelectedIndexChanged;
            dgvOrdenes.SelectionChanged += dgvOrdenes_SelectionChanged;
            dgvDetalleOrden.CellEndEdit += dgvDetalleOrden_CellEndEdit;

            btnNuevoProveedor.Click += btnNuevoProveedor_Click;
            btnGuardarProveedor.Click += btnGuardarProveedor_Click;
            btnEliminarProveedor.Click += btnEliminarProveedor_Click;
            dgvProveedores.SelectionChanged += dgvProveedores_SelectionChanged;
        }

        private void FrmProveedorOrdenCompra_Load(object sender, EventArgs e)
        {
            try
            {
                cboFiltroEstado.Items.Clear();
                cboFiltroEstado.Items.AddRange(new object[] { "Todos", "Pendiente", "Recibida" });
                cboFiltroEstado.SelectedItem = "Pendiente";

                DataTable dtSedes = _servicioInventario.Cargar_Sedes();
                cboSedeOrden.DataSource = dtSedes;
                cboSedeOrden.DisplayMember = "Nom_Sede";
                cboSedeOrden.ValueMember = "ID_Sede";

                if (_usuario != null && !string.IsNullOrWhiteSpace(_usuario.ID_Sede))
                {
                    cboSedeOrden.SelectedValue = _usuario.ID_Sede;
                }

                Cargar_Proveedores_Y_Combos();
                Sugerir_Insumos_Bajo_Stock();
                Listar_Ordenes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el módulo: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Cargar_Proveedores_Y_Combos()
        {
            DataTable dtProveedores = _servicio.Listar_Proveedores();
            dgvProveedores.DataSource = dtProveedores;

            object proveedorSeleccionado = cboProveedorOrden.SelectedValue;
            cboProveedorOrden.DataSource = dtProveedores.Copy();
            cboProveedorOrden.DisplayMember = "Nom_Proveedor";
            cboProveedorOrden.ValueMember = "ID_Proveedor";

            if (proveedorSeleccionado != null)
                cboProveedorOrden.SelectedValue = proveedorSeleccionado;
        }

        private void cboSedeOrden_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSedeOrden.SelectedValue == null || cboSedeOrden.SelectedValue is DataRowView)
                return;

            Sugerir_Insumos_Bajo_Stock();
            Listar_Ordenes();
        }

        private void cboFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            Listar_Ordenes();
        }

        private void btnSugerirStockBajo_Click(object sender, EventArgs e)
        {
            Sugerir_Insumos_Bajo_Stock();
        }

        private void Sugerir_Insumos_Bajo_Stock()
        {
            string idSede = cboSedeOrden.SelectedValue as string;
            if (string.IsNullOrWhiteSpace(idSede))
                return;

            try
            {
                DataTable dtBajo = _servicio.Listar_Insumos_Bajo_Stock(idSede);
                _tablaBorradorOrden.Rows.Clear();

                foreach (DataRow row in dtBajo.Rows)
                {
                    int cant = row["Cantidad_Sugerida"] == DBNull.Value ? 1 : Convert.ToInt32(row["Cantidad_Sugerida"]);
                    decimal precio = row["Precio_Unitario"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Precio_Unitario"]);

                    _tablaBorradorOrden.Rows.Add(
                        row["ID_Insumo"].ToString(),
                        row["Nom_Insumo"].ToString(),
                        row["Unidad"].ToString(),
                        row["Cant_Actual"] == DBNull.Value ? 0 : Convert.ToInt32(row["Cant_Actual"]),
                        row["Stock_Minimo"] == DBNull.Value ? 0 : Convert.ToInt32(row["Stock_Minimo"]),
                        cant,
                        precio,
                        cant * precio
                    );
                }

                Recalcular_Total_Borrador();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvDetalleOrden_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _tablaBorradorOrden.Rows.Count)
                return;

            DataRow row = _tablaBorradorOrden.Rows[e.RowIndex];
            int cantidad = 0;
            decimal precio = 0m;

            int.TryParse(Convert.ToString(row["Cantidad"]), out cantidad);
            decimal.TryParse(Convert.ToString(row["Precio_Unitario"]), NumberStyles.Any, CultureInfo.InvariantCulture, out precio);
            if (precio == 0m)
                decimal.TryParse(Convert.ToString(row["Precio_Unitario"]), out precio);

            if (cantidad < 0) cantidad = 0;
            if (precio < 0m) precio = 0m;

            row["Cantidad"] = cantidad;
            row["Precio_Unitario"] = precio;
            row["Subtotal"] = cantidad * precio;

            Recalcular_Total_Borrador();
        }

        private void Recalcular_Total_Borrador()
        {
            decimal total = 0m;
            foreach (DataRow row in _tablaBorradorOrden.Rows)
            {
                if (row["Subtotal"] != DBNull.Value)
                    total += Convert.ToDecimal(row["Subtotal"]);
            }
            lblTotalOrden.Text = "Total estimado: S/ " + total.ToString("N2");
        }

        private void btnCrearOrden_Click(object sender, EventArgs e)
        {
            try
            {
                string idSede = cboSedeOrden.SelectedValue as string;
                string idProveedor = cboProveedorOrden.SelectedValue as string;

                ENTIDAD_ABASTECIMIENTO orden = new ENTIDAD_ABASTECIMIENTO
                {
                    ID_Sede = idSede,
                    ID_Proveedor = idProveedor,
                    Fecha_Abastecimiento = DateTime.Now,
                    Estado = "Pendiente",
                    Comentario = txtComentarioOrden.Text.Trim(),
                    Detalles = new List<ENTIDAD_DETALLE_ABASTECIMIENTO>()
                };

                foreach (DataRow row in _tablaBorradorOrden.Rows)
                {
                    int cantidad = row["Cantidad"] == DBNull.Value ? 0 : Convert.ToInt32(row["Cantidad"]);
                    if (cantidad <= 0)
                        continue;

                    decimal precio = row["Precio_Unitario"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Precio_Unitario"]);
                    orden.Detalles.Add(new ENTIDAD_DETALLE_ABASTECIMIENTO
                    {
                        ID_Insumo = row["ID_Insumo"].ToString(),
                        Nom_Insumo = row["Nom_Insumo"].ToString(),
                        Cantidad = cantidad,
                        Precio_Unitario = precio
                    });
                }

                _servicio.Crear_Orden_Compra(orden);

                MessageBox.Show(
                    "Orden de compra " + orden.ID_Abastecimiento + " creada en estado Pendiente.",
                    "Orden creada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtComentarioOrden.Clear();
                Listar_Ordenes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo crear la orden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefrescarOrdenes_Click(object sender, EventArgs e)
        {
            Listar_Ordenes();
        }

        private void Listar_Ordenes()
        {
            try
            {
                string idSede = cboSedeOrden.SelectedValue as string;
                string estado = cboFiltroEstado.SelectedItem as string;

                DataTable dt = _servicio.Listar_Ordenes_Compra(idSede, estado);
                dgvOrdenes.DataSource = dt;

                if (dgvOrdenes.Rows.Count > 0)
                {
                    string idOrden = dgvOrdenes.Rows[0].Cells["ID_Abastecimiento"].Value?.ToString();
                    Cargar_Detalle_Orden_Guardada(idOrden);
                }
                else
                {
                    dgvItemsOrdenGuardada.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvOrdenes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrdenes.CurrentRow == null)
                return;

            string idOrden = dgvOrdenes.CurrentRow.Cells["ID_Abastecimiento"].Value?.ToString();
            Cargar_Detalle_Orden_Guardada(idOrden);
        }

        private void Cargar_Detalle_Orden_Guardada(string idAbastecimiento)
        {
            if (string.IsNullOrWhiteSpace(idAbastecimiento))
            {
                dgvItemsOrdenGuardada.DataSource = null;
                return;
            }

            dgvItemsOrdenGuardada.DataSource = _servicio.Obtener_Detalle_Orden(idAbastecimiento);
        }

        private void btnMarcarRecibida_Click(object sender, EventArgs e)
        {
            if (dgvOrdenes.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una orden de compra de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string idOrden = dgvOrdenes.CurrentRow.Cells["ID_Abastecimiento"].Value?.ToString();
            string estadoActual = dgvOrdenes.CurrentRow.Cells["Estado"].Value?.ToString();

            if (!string.Equals(estadoActual, "Pendiente", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Solo puedes marcar como recibidas las órdenes en estado Pendiente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _servicio.Marcar_Orden_Recibida(idOrden);
                MessageBox.Show(
                    "Orden " + idOrden + " marcada como Recibida. El stock de la sede fue actualizado.",
                    "Mercadería recibida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Listar_Ordenes();
                Sugerir_Insumos_Bajo_Stock();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo recibir la orden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // --- Pestaña Proveedores ---

        private void btnNuevoProveedor_Click(object sender, EventArgs e)
        {
            Limpiar_Formulario_Proveedor();
        }

        private void Limpiar_Formulario_Proveedor()
        {
            txtIdProveedor.Clear();
            txtNomProveedor.Clear();
            txtDirProveedor.Clear();
            txtTelProveedor.Clear();
            txtEmailProveedor.Clear();
            txtNomProveedor.Focus();
        }

        private void dgvProveedores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null)
                return;

            DataGridViewRow row = dgvProveedores.CurrentRow;
            txtIdProveedor.Text = Convert.ToString(row.Cells["ID_Proveedor"].Value);
            txtNomProveedor.Text = Convert.ToString(row.Cells["Nom_Proveedor"].Value);
            txtDirProveedor.Text = Convert.ToString(row.Cells["Dir_Proveedor"].Value);
            txtTelProveedor.Text = Convert.ToString(row.Cells["Tel_Proveedor"].Value);
            txtEmailProveedor.Text = Convert.ToString(row.Cells["Email"].Value);
        }

        private void btnGuardarProveedor_Click(object sender, EventArgs e)
        {
            try
            {
                ENTIDAD_PROVEEDOR proveedor = new ENTIDAD_PROVEEDOR
                {
                    ID_Proveedor = txtIdProveedor.Text.Trim(),
                    Nom_Proveedor = txtNomProveedor.Text.Trim(),
                    Dir_Proveedor = txtDirProveedor.Text.Trim(),
                    Tel_Proveedor = txtTelProveedor.Text.Trim(),
                    Email = txtEmailProveedor.Text.Trim()
                };

                if (string.IsNullOrWhiteSpace(proveedor.ID_Proveedor))
                {
                    _servicio.Guardar_Proveedor(proveedor);
                    MessageBox.Show("Proveedor " + proveedor.ID_Proveedor + " registrado.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _servicio.Actualizar_Proveedor(proveedor);
                    MessageBox.Show("Proveedor " + proveedor.ID_Proveedor + " actualizado.", "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Cargar_Proveedores_Y_Combos();
                Limpiar_Formulario_Proveedor();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminarProveedor_Click(object sender, EventArgs e)
        {
            string id = txtIdProveedor.Text.Trim();
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Selecciona un proveedor de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "¿Eliminar al proveedor " + txtNomProveedor.Text.Trim() + "?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _servicio.Eliminar_Proveedor(id);
                MessageBox.Show("Proveedor eliminado.", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Cargar_Proveedores_Y_Combos();
                Limpiar_Formulario_Proveedor();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
