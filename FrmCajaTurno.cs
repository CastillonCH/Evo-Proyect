
using System;
using System.Drawing;
using System.Windows.Forms;
using ENTIDADES;
using NEGOCIO;

namespace RESTAURANTEFINAL
{
    // Control de apertura y cierre de caja por sede.
    public partial class FrmCajaTurno : Form
    {
        private readonly ServicioCajaTurno _servicio;
        private readonly ENTIDAD_USUARIO _usuario;

        private ENTIDAD_RESUMEN_CAJA _resumen;
        private bool _cargando;

        // SOLID: DIP - recibe el servicio mediante el constructor.
        public FrmCajaTurno(
            ServicioCajaTurno servicio,
            ENTIDAD_USUARIO usuario)
        {
            InitializeComponent();

            _servicio = servicio;
            _usuario = usuario;

            BackColor = Estilo.Fondo;

            Estilo.Grid(dgvPagos);

            Estilo.Boton(btnActualizar, Estilo.Negro);
            Estilo.Boton(btnAbrir, Estilo.Acento);
            Estilo.Boton(btnCerrar, Estilo.Acento);
            Estilo.Boton(btnHistorial, Estilo.GrisOscuro);

            lblEstado.ForeColor = Estilo.Negro;
            lblEsperado.ForeColor = Estilo.Negro;

            lblInicial.Paint += Indicador_Paint;
            lblTotalVentas.Paint += Indicador_Paint;
            lblTotalEfectivo.Paint += Indicador_Paint;
            lblEsperado.Paint += Indicador_Paint;
        }

        private void FrmCajaTurno_Load(object sender, EventArgs e)
        {
            if (!ServicioCajaTurno.Puede_Operar(_usuario))
            {
                pnlContenido.Enabled = false;
                btnActualizar.Enabled = false;

                lblEstado.ForeColor = Estilo.Rojo;
                lblEstado.Text = "Acceso no autorizado";
                lblTurno.Text =
                    "El usuario no tiene permisos para operar la caja.";

                return;
            }

            btnHistorial.Visible = ServicioCajaTurno.Puede_Ver_Historial(_usuario);

            txtResponsable.Text = _usuario.Nombre_Empleado;
            txtSede.Text = _usuario.Nom_Sede;

            Cargar_Turno();
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            if (!ServicioCajaTurno.Puede_Ver_Historial(_usuario))
                return;

            using (FrmHistorialCaja historial =
                new FrmHistorialCaja(_servicio, _usuario))
            {
                historial.ShowDialog(this);
            }

            Cargar_Turno();
        }

        // ------------------------------------------------ Consulta

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Cargar_Turno();
        }

        private void Cargar_Turno()
        {
            if (_cargando)
                return;

            try
            {
                _cargando = true;
                pnlContenido.Enabled = false;
                btnActualizar.Enabled = false;

                int? idAnterior = _resumen != null
                    ? (int?)_resumen.Turno.ID_Caja_Turno
                    : null;

                _resumen = _servicio.Cargar_Resumen(_usuario);

                if (_resumen == null)
                {
                    Mostrar_Apertura();
                }
                else
                {
                    bool nuevoTurno =
                        idAnterior != _resumen.Turno.ID_Caja_Turno;

                    Mostrar_Turno_Abierto(nuevoTurno);
                }

                pnlContenido.Enabled = true;
            }
            catch (Exception ex)
            {
                _resumen = null;

                pnlApertura.Visible = false;
                pnlTurno.Visible = false;

                lblEstado.Text = "No se pudo consultar la caja";
                lblEstado.ForeColor = Estilo.Rojo;
                lblTurno.Text = "Presione Actualizar para reintentar.";

                MessageBox.Show(
                    ex.Message,
                    "Control de caja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _cargando = false;
                btnActualizar.Enabled = true;
            }

            Calcular_Cuadre();
        }

        // ------------------------------------------ Vista apertura

        private void Mostrar_Apertura()
        {
            pnlTurno.Visible = false;
            chkConteo.Checked = false;
            pnlApertura.Visible = true;
            pnlApertura.BringToFront();

            lblEstado.Text = "CAJA CERRADA";
            lblEstado.ForeColor = Estilo.GrisOscuro;

            lblTurno.Text =
                _usuario.Nom_Sede +
                "  ·  No existe un turno abierto.";

            dgvPagos.DataSource = null;

            nudEfectivoContado.Value = 0;
            txtObsCierre.Clear();

            btnAbrir.Enabled = true;
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if (_cargando)
                return;

            decimal montoInicial = nudMontoInicial.Value;

            DialogResult respuesta = MessageBox.Show(
                "¿Desea abrir la caja de " + _usuario.Nom_Sede +
                " con un monto inicial de " +
                Formato_Monto(montoInicial) + "?",
                "Apertura de caja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                btnAbrir.Enabled = false;

                int idTurno = _servicio.Abrir(
                    _usuario,
                    montoInicial,
                    txtObsApertura.Text);

                nudMontoInicial.Value = 0;
                txtObsApertura.Clear();

                MessageBox.Show(
                    "Turno de caja N.° " + idTurno +
                    " abierto correctamente.",
                    "Control de caja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Cargar_Turno();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Control de caja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Cargar_Turno();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Cargar_Turno();
            }
        }

        // --------------------------------------- Vista turno abierto

        private void Mostrar_Turno_Abierto(bool nuevoTurno)
        {
            pnlApertura.Visible = false;
            pnlTurno.Visible = true;
            pnlTurno.BringToFront();

            ENTIDAD_CAJA_TURNO turno = _resumen.Turno;

            lblEstado.Text = "CAJA ABIERTA";
            lblEstado.ForeColor = Estilo.Verde;

            lblTurno.Text =
                "Turno N.° " + turno.ID_Caja_Turno +
                "  ·  " + _usuario.Nom_Sede +
                "  ·  Apertura: " +
                turno.Fec_Apertura.ToString("dd/MM/yyyy HH:mm");

            lblInicial.Text =
                "Monto inicial\n" +
                Formato_Monto(turno.Monto_Inicial);

            lblTotalVentas.Text =
                "Total vendido\n" +
                Formato_Monto(_resumen.Total_Ventas);

            lblTotalEfectivo.Text =
                "Ventas en efectivo\n" +
                Formato_Monto(_resumen.Total_Efectivo);

            lblEsperado.Text =
                "Efectivo esperado\n" +
                Formato_Monto(_resumen.Efectivo_Esperado);

            dgvPagos.DataSource = _resumen.Pagos;

            lblCantidadVentas.Text =
                _resumen.Cantidad_Ventas + " venta(s)" +
                "  ·  Total: " +
                Formato_Monto(_resumen.Total_Ventas);

            if (nuevoTurno)
            {
                nudEfectivoContado.Value = 0;
                txtObsCierre.Clear();
                chkConteo.Checked = false;
            }

            btnCerrar.Enabled = chkConteo.Checked;
        }

        // -------------------------------------------- Cuadre de caja

        private void nudEfectivoContado_ValueChanged(object sender, EventArgs e)
        {
            chkConteo.Checked = false;
            Calcular_Cuadre();
        }

        private void chkConteo_CheckedChanged(object sender, EventArgs e)
        {
            Calcular_Cuadre();
        }

        private void Indicador_Paint(object sender, PaintEventArgs e)
        {
            Control indicador = sender as Control;

            if (indicador == null)
                return;

            using (SolidBrush brocha =
                new SolidBrush(Estilo.Acento))
            {
                e.Graphics.FillRectangle(
                    brocha, 0, 0, 5, indicador.Height);
            }
        }

        private void Calcular_Cuadre()
        {
            if (_cargando || _resumen == null)
                return;

            btnCerrar.Enabled = chkConteo.Checked;

            btnCerrar.BackColor = chkConteo.Checked
                ? Estilo.Acento
                : Color.Gainsboro;

            btnCerrar.ForeColor = chkConteo.Checked
                ? Estilo.Negro
                : Color.Gray;

            if (!chkConteo.Checked && nudEfectivoContado.Value == 0)
            {
                lblDiferencia.ForeColor = Estilo.GrisOscuro;
                lblDiferencia.BackColor = Estilo.Fondo;
                lblDiferencia.Text =
                    "Pendiente de conteo\nIngrese el efectivo contado";

                return;
            }

            decimal diferencia =
                ServicioCajaTurno.Calcular_Diferencia(
                    _resumen.Efectivo_Esperado,
                    nudEfectivoContado.Value);

            if (diferencia < 0)
            {
                lblDiferencia.ForeColor = Estilo.Rojo;
                lblDiferencia.BackColor = Estilo.RojoClaro;

                lblDiferencia.Text =
                    "Faltante\n" +
                    Formato_Monto(Math.Abs(diferencia));
            }
            else if (diferencia > 0)
            {
                lblDiferencia.ForeColor = Estilo.Verde;
                lblDiferencia.BackColor = Estilo.Fondo;

                lblDiferencia.Text =
                    "Sobrante\n" +
                    Formato_Monto(diferencia);
            }
            else
            {
                lblDiferencia.ForeColor = Estilo.Verde;
                lblDiferencia.BackColor = Estilo.Fondo;

                lblDiferencia.Text =
                    "Caja cuadrada\n" +
                    Formato_Monto(0);
            }
        }

        // -------------------------------------------------- Cierre

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (_cargando || _resumen == null)
                return;

            if (!chkConteo.Checked)
            {
                MessageBox.Show(
                    "Debe confirmar el efectivo contado antes del cierre.",
                    "Control de caja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                int idTurno = _resumen.Turno.ID_Caja_Turno;
                decimal contado = nudEfectivoContado.Value;

                // Actualiza el resumen antes de confirmar el cierre.
                Cargar_Turno();

                if (_resumen == null ||
                    _resumen.Turno.ID_Caja_Turno != idTurno)
                {
                    MessageBox.Show(
                        "El turno de caja ya no se encuentra abierto.",
                        "Control de caja",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                decimal esperado = _resumen.Efectivo_Esperado;

                decimal diferencia =
                    ServicioCajaTurno.Calcular_Diferencia(
                        esperado, contado);

                string estadoCuadre = diferencia < 0
                    ? "Faltante"
                    : diferencia > 0
                        ? "Sobrante"
                        : "Caja cuadrada";

                string mensaje =
                    "¿Confirma el cierre del turno N.° " +
                    idTurno + "?\n\n" +
                    "Total vendido: " +
                    Formato_Monto(_resumen.Total_Ventas) + "\n" +
                    "Efectivo esperado: " +
                    Formato_Monto(esperado) + "\n" +
                    "Efectivo contado: " +
                    Formato_Monto(contado) + "\n" +
                    estadoCuadre + ": " +
                    Formato_Monto(Math.Abs(diferencia)) + "\n\n" +
                    "Esta operación finalizará el turno.";

                DialogResult respuesta = MessageBox.Show(
                    mensaje,
                    "Cierre de caja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (respuesta != DialogResult.Yes)
                    return;

                btnCerrar.Enabled = false;

                _servicio.Cerrar(
                    _usuario,
                    idTurno,
                    contado,
                    txtObsCierre.Text,
                    _resumen.Total_Ventas,
                    _resumen.Total_Efectivo);

                MessageBox.Show(
                    "El turno N.° " + idTurno +
                    " fue cerrado correctamente.",
                    "Control de caja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Cargar_Turno();

                if (!chkConteo.Checked)
                    return;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Control de caja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Cargar_Turno();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Cargar_Turno();
            }
        }

        private static string Formato_Monto(decimal monto)
        {
            return "S/ " + monto.ToString("N2");
        }
    }
}
