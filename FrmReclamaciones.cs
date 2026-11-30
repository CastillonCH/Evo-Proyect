using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ENTIDADES;
using NEGOCIO;

namespace RESTAURANTEFINAL
{
    // Libro de Reclamaciones: el cajero o el administrador registra la hoja a partir del comprobante;
    // el administrador responde y la marca como atendida. Los pendientes fuera de plazo se resaltan en rojo.
    public partial class FrmReclamaciones : Form
    {
        private const string ADMINISTRADOR = "Administrador";
        private const string TODOS = "Todos";
        private const string TODA_LA_COMPRA = "(Toda la compra)";

        private readonly ServicioReclamos _servicio;
        private readonly ENTIDAD_USUARIO _usuario;
        private ENTIDAD_VENTA_RECLAMO _venta;
        private bool _cargando;

        // SOLID: DIP – recibe ServicioReclamos (que a su vez usa IReclamoRepositorio)
        public FrmReclamaciones(ServicioReclamos servicio, ENTIDAD_USUARIO usuario)
        {
            InitializeComponent();
            _servicio = servicio;
            _usuario = usuario;

            Estilo.Grid(dgvReclamos);
            Estilo.Boton(btnBuscar, Estilo.Negro);
            Estilo.Boton(btnRegistrar, Estilo.Acento);
            Estilo.Boton(btnLimpiar, Estilo.GrisOscuro);
            Estilo.Boton(btnActualizar, Estilo.Negro);
            Estilo.Boton(btnResponder, Estilo.Verde);
            AcceptButton = btnBuscar;
        }

        private bool Es_Administrador
        {
            get { return _usuario.Perfil == ADMINISTRADOR; }
        }

        private void FrmReclamaciones_Load(object sender, EventArgs e)
        {
            try
            {
                _cargando = true;
                cboEstado.Items.AddRange(new object[] { TODOS, EstadosReclamo.PENDIENTE, EstadosReclamo.ATENDIDO });
                cboEstado.SelectedItem = Es_Administrador ? EstadosReclamo.PENDIENTE : TODOS;

                // El administrador ve todas las sedes; el cajero solo la suya
                DataTable sedes = _servicio.Cargar_Sedes();
                DataRow todas = sedes.NewRow();
                todas["ID_Sede"] = DBNull.Value;
                todas["Nom_Sede"] = "Todas las sedes";
                sedes.Rows.InsertAt(todas, 0);
                cboSede.DataSource = sedes;
                cboSede.DisplayMember = "Nom_Sede";
                cboSede.ValueMember = "ID_Sede";
                if (Es_Administrador)
                    cboSede.SelectedIndex = 0;
                else
                    cboSede.SelectedValue = _usuario.ID_Sede;
                cboSede.Enabled = Es_Administrador;
                _cargando = false;

                Limpiar_Formulario();
                Cargar_Bandeja();
            }
            catch (Exception ex)
            {
                _cargando = false;
                MessageBox.Show("Error al cargar el libro de reclamaciones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------- Registro de la hoja
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                _venta = _servicio.Buscar_Venta(txtCodigo.Text);
                txtCodigo.Text = _venta.ID_Venta;
                lblVenta.ForeColor = Estilo.Negro;
                lblVenta.Text = _venta.Tipo_Comprobante + "  ·  Venta " + _venta.ID_Venta + "  ·  Pedido " + _venta.ID_Pedido + "\n" +
                                _venta.Fec_Venta.ToString("dd/MM/yyyy HH:mm") + "  ·  " + _venta.Nom_Sede +
                                "  ·  S/ " + _venta.Monto_Total.ToString("N2") + "\n" +
                                "Cliente: " + (_venta.Es_Cliente_Varios ? "Cliente varios" : _venta.Cliente);

                List<ENTIDAD_PRODUCTO_VENDIDO> productos = new List<ENTIDAD_PRODUCTO_VENDIDO>
                {
                    new ENTIDAD_PRODUCTO_VENDIDO { ID_Detalle_Venta = null, Nom_Plato = TODA_LA_COMPRA }
                };
                productos.AddRange(_venta.Productos);
                cboProducto.DataSource = productos;
                cboProducto.DisplayMember = "Descripcion";
                cboProducto.ValueMember = "ID_Detalle_Venta";

                // Si la venta tiene cliente registrado se completan sus datos (se pueden corregir)
                if (!_venta.Es_Cliente_Varios)
                {
                    txtNombre.Text = _venta.Cliente;
                    txtContacto.Text = _venta.Contacto;
                }
                Habilitar_Registro(true);
                rbTipo_CheckedChanged(null, EventArgs.Empty);
                txtNombre.Focus();
            }
            catch (Exception ex)
            {
                _venta = null;
                Habilitar_Registro(false);
                lblVenta.ForeColor = Estilo.Rojo;
                lblVenta.Text = ex.Message;
            }
        }

        // Una queja es sobre la atención: no se elige producto
        private void rbTipo_CheckedChanged(object sender, EventArgs e)
        {
            bool esReclamo = rbReclamo.Checked;
            cboProducto.Enabled = esReclamo && _venta != null;
            if (!esReclamo && cboProducto.Items.Count > 0)
                cboProducto.SelectedIndex = 0;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (_venta == null)
            {
                MessageBox.Show("Busque primero la venta del comprobante.", "Libro de Reclamaciones", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ENTIDAD_PRODUCTO_VENDIDO producto = cboProducto.SelectedItem as ENTIDAD_PRODUCTO_VENDIDO;
            ENTIDAD_RECLAMO reclamo = new ENTIDAD_RECLAMO
            {
                ID_Venta = _venta.ID_Venta,
                ID_Detalle_Venta = producto != null ? producto.ID_Detalle_Venta : null,
                Tipo = rbReclamo.Checked ? TiposReclamo.RECLAMO : TiposReclamo.QUEJA,
                Nom_Consumidor = txtNombre.Text,
                Doc_Consumidor = txtDocumento.Text,
                Contacto_Consumidor = txtContacto.Text,
                Detalle = txtDetalle.Text,
                Pedido_Consumidor = txtPedido.Text
            };

            try
            {
                string codigo = _servicio.Registrar(reclamo);
                MessageBox.Show("Hoja de reclamación " + codigo + " registrada.\n\n" +
                                "Entregue el código al consumidor. Plazo de respuesta: " +
                                ServicioReclamos.PLAZO_DIAS_HABILES + " días hábiles.",
                                "Libro de Reclamaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar_Formulario();
                Cargar_Bandeja();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Libro de Reclamaciones", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar_Formulario();
        }

        private void Limpiar_Formulario()
        {
            _venta = null;
            txtCodigo.Clear();
            lblVenta.ForeColor = Color.FromArgb(97, 97, 97);
            lblVenta.Text = "Busque la venta para registrar el reclamo.";
            cboProducto.DataSource = null;
            rbReclamo.Checked = true;
            txtNombre.Clear();
            txtDocumento.Clear();
            txtContacto.Clear();
            txtDetalle.Clear();
            txtPedido.Clear();
            Habilitar_Registro(false);
            txtCodigo.Focus();
        }

        // Los datos del consumidor se llenan recién cuando la venta existe
        private void Habilitar_Registro(bool habilitar)
        {
            foreach (Control control in new Control[] { rbReclamo, rbQueja, cboProducto, txtNombre, txtDocumento,
                                                        txtContacto, txtDetalle, txtPedido, btnRegistrar })
                control.Enabled = habilitar;
        }

        // ---------------------------------------------------------------- Bandeja y respuesta
        private void Filtros_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_cargando)
                Cargar_Bandeja();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Cargar_Bandeja();
        }

        private void Cargar_Bandeja()
        {
            try
            {
                string idSede = cboSede.SelectedValue as string;
                string estado = cboEstado.SelectedItem as string;
                List<ENTIDAD_RECLAMO> reclamos = _servicio.Cargar_Reclamos(idSede, estado == TODOS ? null : estado);
                dgvReclamos.DataSource = reclamos;

                int pendientes = reclamos.Count(r => r.Estado == EstadosReclamo.PENDIENTE);
                int vencidos = reclamos.Count(r => r.Vencido);
                lblResumen.ForeColor = vencidos > 0 ? Estilo.Rojo : Estilo.Negro;
                lblResumen.Text = pendientes + " pendiente(s)" + (vencidos > 0 ? "  ·  " + vencidos + " fuera de plazo" : "");
                Mostrar_Seleccion(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvReclamos_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            string[] visibles = { "ID_Reclamo", "Fec_Registro", "Tipo", "Estado", "ID_Venta", "Nom_Sede", "Nom_Consumidor", "Dias_Habiles" };
            foreach (DataGridViewColumn columna in dgvReclamos.Columns)
                columna.Visible = visibles.Contains(columna.Name);

            Encabezado("ID_Reclamo", "Código");
            Encabezado("Fec_Registro", "Fecha");
            Encabezado("ID_Venta", "Venta");
            Encabezado("Nom_Sede", "Sede");
            Encabezado("Nom_Consumidor", "Consumidor");
            Encabezado("Dias_Habiles", "Días háb.");
            if (dgvReclamos.Columns.Contains("Fec_Registro"))
                dgvReclamos.Columns["Fec_Registro"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            // Pendiente fuera de plazo en rojo; atendido en gris
            foreach (DataGridViewRow fila in dgvReclamos.Rows)
            {
                ENTIDAD_RECLAMO reclamo = (ENTIDAD_RECLAMO)fila.DataBoundItem;
                if (reclamo.Vencido)
                    fila.DefaultCellStyle.BackColor = Estilo.RojoClaro;
                else if (reclamo.Estado == EstadosReclamo.ATENDIDO)
                    fila.DefaultCellStyle.ForeColor = Color.Gray;
            }
        }

        private void Encabezado(string columna, string texto)
        {
            if (dgvReclamos.Columns.Contains(columna))
                dgvReclamos.Columns[columna].HeaderText = texto;
        }

        private void dgvReclamos_SelectionChanged(object sender, EventArgs e)
        {
            ENTIDAD_RECLAMO reclamo = dgvReclamos.CurrentRow != null && dgvReclamos.CurrentRow.Selected
                ? dgvReclamos.CurrentRow.DataBoundItem as ENTIDAD_RECLAMO
                : null;
            Mostrar_Seleccion(reclamo);
        }

        private ENTIDAD_RECLAMO Reclamo_Seleccionado()
        {
            if (dgvReclamos.CurrentRow == null || !dgvReclamos.CurrentRow.Selected)
                return null;
            return dgvReclamos.CurrentRow.DataBoundItem as ENTIDAD_RECLAMO;
        }

        private void Mostrar_Seleccion(ENTIDAD_RECLAMO reclamo)
        {
            if (reclamo == null)
            {
                lblSeleccion.ForeColor = Color.FromArgb(97, 97, 97);
                lblSeleccion.Text = "Seleccione un reclamo de la lista." +
                                    (Es_Administrador ? "" : "\nSolo el administrador puede responder reclamos.");
                txtRespuesta.Clear();
                txtRespuesta.ReadOnly = true;
                btnResponder.Enabled = false;
                return;
            }

            lblSeleccion.ForeColor = reclamo.Vencido ? Estilo.Rojo : Estilo.Negro;
            lblSeleccion.Text = reclamo.ID_Reclamo + "  ·  " + reclamo.Tipo + "  ·  " + reclamo.Producto +
                                "  ·  " + reclamo.Dias_Habiles + " de " + ServicioReclamos.PLAZO_DIAS_HABILES + " días hábiles\n" +
                                reclamo.Nom_Consumidor + "  ·  Doc. " + reclamo.Doc_Consumidor + "  ·  " + reclamo.Contacto_Consumidor + "\n" +
                                "Detalle: " + reclamo.Detalle + "\n" +
                                "Solicita: " + reclamo.Pedido_Consumidor;

            bool pendiente = reclamo.Estado == EstadosReclamo.PENDIENTE;
            txtRespuesta.Text = pendiente ? "" : reclamo.Respuesta +
                                (reclamo.Fec_Respuesta.HasValue ? "   (" + reclamo.Fec_Respuesta.Value.ToString("dd/MM/yyyy") + ")" : "");
            txtRespuesta.ReadOnly = !(pendiente && Es_Administrador);
            btnResponder.Enabled = pendiente && Es_Administrador;
        }

        private void btnResponder_Click(object sender, EventArgs e)
        {
            ENTIDAD_RECLAMO reclamo = Reclamo_Seleccionado();
            try
            {
                _servicio.Responder(reclamo, txtRespuesta.Text, _usuario);
                MessageBox.Show("Reclamo " + reclamo.ID_Reclamo + " atendido.\nComunique la respuesta al consumidor: " +
                                reclamo.Contacto_Consumidor, "Libro de Reclamaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Cargar_Bandeja();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Libro de Reclamaciones", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
