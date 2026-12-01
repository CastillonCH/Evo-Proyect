using System;
using System.Data;
using System.Windows.Forms;
using ENTIDADES;
using NEGOCIO;

namespace RESTAURANTEFINAL
{
    public partial class FrmMerma : Form
    {
        private readonly ServicioMerma _servicioMerma;
        private readonly ServicioInventario _servicioInventario;
        private readonly IInventarioRepositorio _inventarioRepo;
        private readonly ENTIDAD_USUARIO _usuario;
        private bool _cargando;

        public FrmMerma(ServicioMerma servicioMerma,
                        ServicioInventario servicioInventario,
                        IInventarioRepositorio inventarioRepo,
                        ENTIDAD_USUARIO usuario)
        {
            InitializeComponent();
            _servicioMerma = servicioMerma;
            _servicioInventario = servicioInventario;
            _inventarioRepo = inventarioRepo;
            _usuario = usuario;

            Estilo.Grid(dgvMermas);
            Estilo.Boton(btnRegistrar, Estilo.Acento);
            Estilo.Boton(btnLimpiar, Estilo.GrisOscuro);
            Estilo.Boton(btnRefrescar, Estilo.Negro);
        }

        private void FrmMerma_Load(object sender, EventArgs e)
        {
            try
            {
                _cargando = true;

                cboSede.DataSource = _servicioInventario.Cargar_Sedes();
                cboSede.DisplayMember = "Nom_Sede";
                cboSede.ValueMember = "ID_Sede";
                if (!string.IsNullOrWhiteSpace(_usuario?.ID_Sede))
                    cboSede.SelectedValue = _usuario.ID_Sede;
                cboSede.Enabled = _usuario?.Perfil == "Administrador";

                cboInsumo.DataSource = _servicioInventario.Cargar_Insumos();
                cboInsumo.DisplayMember = "Nombre";
                cboInsumo.ValueMember = "ID_Insumo";

                cboMotivo.Items.Clear();
                cboMotivo.Items.AddRange(new object[]
                {
                    "Caducidad / Vencimiento",
                    "Derrame",
                    "Rotura / Daño",
                    "Mala manipulación",
                    "Plaga / Contaminación",
                    "Otro"
                });
                if (cboMotivo.Items.Count > 0)
                    cboMotivo.SelectedIndex = 0;

                _cargando = false;

                Actualizar_Stock_Disponible();
                Cargar_Historial();
            }
            catch (Exception ex)
            {
                _cargando = false;
                MessageBox.Show("Error al cargar el módulo de mermas: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string Sede_Seleccionada()
        {
            return cboSede.SelectedValue as string;
        }

        private void Actualizar_Stock_Disponible()
        {
            string idSede = Sede_Seleccionada();
            string idInsumo = cboInsumo.SelectedValue as string;
            DataRowView insumo = cboInsumo.SelectedItem as DataRowView;
            string unidad = insumo != null && insumo.Row.Table.Columns.Contains("Unidad")
                ? insumo["Unidad"].ToString()
                : string.Empty;

            if (string.IsNullOrWhiteSpace(idSede) || string.IsNullOrWhiteSpace(idInsumo))
            {
                lblStockValor.Text = "0 " + unidad;
                return;
            }

            try
            {
                decimal stock = _inventarioRepo.Obtener_Stock(idSede, idInsumo);
                lblStockValor.Text = stock.ToString("#,0.###") + (string.IsNullOrWhiteSpace(unidad) ? "" : " " + unidad);
            }
            catch
            {
                lblStockValor.Text = "—";
            }
        }

        private void Cargar_Historial()
        {
            try
            {
                DataTable dt = _servicioMerma.Cargar_Mermas(Sede_Seleccionada());
                dgvMermas.DataSource = dt;
                Aplicar_Filtro();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el historial de mermas: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Aplicar_Filtro()
        {
            DataTable tabla = dgvMermas.DataSource as DataTable;
            if (tabla == null)
                return;

            tabla.DefaultView.RowFilter = AyudaCRUD.Filtro_Texto(txtBuscar.Text, "ID_Merma", "Nom_Insumo", "Motivo", "Nom_Sede");
        }

        private void cboSede_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando)
                return;

            Actualizar_Stock_Disponible();
            Cargar_Historial();
        }

        private void cboInsumo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando)
                return;

            Actualizar_Stock_Disponible();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            Aplicar_Filtro();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            Actualizar_Stock_Disponible();
            Cargar_Historial();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            nudCantidad.Value = 0m;
            if (cboMotivo.Items.Count > 0)
                cboMotivo.SelectedIndex = 0;
            txtComentario.Clear();
            Actualizar_Stock_Disponible();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            ENTIDAD_MERMA merma = new ENTIDAD_MERMA
            {
                ID_Sede = Sede_Seleccionada(),
                ID_Insumo = cboInsumo.SelectedValue as string,
                Cantidad = nudCantidad.Value,
                Motivo = cboMotivo.SelectedItem as string,
                Comentario = txtComentario.Text,
                ID_Usuario = _usuario?.ID_Usuario
            };

            try
            {
                string nuevoId = _servicioMerma.Registrar_Merma(merma);
                MessageBox.Show("Merma " + nuevoId + " registrada y stock actualizado.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnLimpiar_Click(null, EventArgs.Empty);
                Cargar_Historial();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}