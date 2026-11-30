
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ENTIDADES;
using NEGOCIO;

namespace RESTAURANTEFINAL
{
    public class FrmHistorialCaja : Form
    {
        private readonly ServicioCajaTurno _servicio;
        private readonly ENTIDAD_USUARIO _usuario;

        private ComboBox cboSede;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private DataGridView dgvHistorial;
        private Label lblResumen;

        public FrmHistorialCaja(
            ServicioCajaTurno servicio,
            ENTIDAD_USUARIO usuario)
        {
            _servicio = servicio;
            _usuario = usuario;

            Inicializar_Controles();

            Load += FrmHistorialCaja_Load;
        }

        // --------------------------------------------- Diseño

        private void Inicializar_Controles()
        {
            Text = "Historial de turnos de caja";
            Font = Estilo.Fuente;
            BackColor = Estilo.Fondo;

            ClientSize = new Size(1100, 570);
            MinimumSize = new Size(850, 450);

            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;

            Panel pnlTitulo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.White
            };

            Label lblTitulo = new Label
            {
                Text = "Historial de turnos de caja",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 16F,
                    FontStyle.Bold),
                ForeColor = Estilo.Negro,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };

            Panel pnlLinea = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 4,
                BackColor = Estilo.Acento
            };

            pnlTitulo.Controls.Add(lblTitulo);
            pnlTitulo.Controls.Add(pnlLinea);

            // Filtros siguiendo el estilo de Reportes

            FlowLayoutPanel pnlFiltros =
                new FlowLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 88,
                    Padding = new Padding(8),
                    BackColor = Color.White,
                    WrapContents = true,
                    AutoScroll = true
                };

            cboSede = new ComboBox
            {
                Width = 175,
                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            dtpDesde = new DateTimePicker
            {
                Width = 115,
                Format = DateTimePickerFormat.Short
            };

            dtpHasta = new DateTimePicker
            {
                Width = 115,
                Format = DateTimePickerFormat.Short
            };

            Button btnAplicar = new Button
            {
                Text = "Aplicar",
                Size = new Size(100, 32)
            };

            Button btnHoy = new Button
            {
                Text = "Hoy",
                Size = new Size(65, 32)
            };

            Button btnHistorico = new Button
            {
                Text = "Histórico",
                Size = new Size(105, 32)
            };

            Estilo.Boton(btnAplicar, Estilo.Acento);
            Estilo.Boton(btnHoy, Estilo.GrisOscuro);
            Estilo.Boton(btnHistorico, Estilo.GrisOscuro);

            btnAplicar.Click += btnAplicar_Click;
            btnHoy.Click += btnHoy_Click;
            btnHistorico.Click += btnHistorico_Click;

            pnlFiltros.Controls.Add(Crear_Etiqueta("Sede"));
            pnlFiltros.Controls.Add(cboSede);

            pnlFiltros.Controls.Add(Crear_Etiqueta("Desde"));
            pnlFiltros.Controls.Add(dtpDesde);

            pnlFiltros.Controls.Add(Crear_Etiqueta("Hasta"));
            pnlFiltros.Controls.Add(dtpHasta);

            pnlFiltros.Controls.Add(btnAplicar);
            pnlFiltros.Controls.Add(btnHoy);
            pnlFiltros.Controls.Add(btnHistorico);

            dgvHistorial = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                ReadOnly = true,
                RowHeadersVisible = false
            };

            Estilo.Grid(dgvHistorial);

            dgvHistorial.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvHistorial.ScrollBars = ScrollBars.Both;
            dgvHistorial.RowTemplate.Height = 32;

            dgvHistorial.CellFormatting +=
                dgvHistorial_CellFormatting;

            lblResumen = new Label
            {
                Dock = DockStyle.Fill,
                Text = "0 turnos encontrados",
                Font = Estilo.FuenteNegrita,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };

            Button btnSalir = new Button
            {
                Text = "Cerrar",
                Dock = DockStyle.Right,
                Width = 120
            };

            Estilo.Boton(btnSalir, Estilo.GrisOscuro);

            btnSalir.Click += (s, e) => Close();

            Panel pnlInferior = new Panel
            {
                Height = 45,
                Dock = DockStyle.Bottom,
                BackColor = Color.White,
                Padding = new Padding(5)
            };

            pnlInferior.Controls.Add(lblResumen);
            pnlInferior.Controls.Add(btnSalir);

            Panel pnlTabla = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            pnlTabla.Controls.Add(dgvHistorial);

            Controls.Add(pnlTabla);
            Controls.Add(pnlInferior);
            Controls.Add(pnlFiltros);
            Controls.Add(pnlTitulo);
        }

        private Label Crear_Etiqueta(string texto)
        {
            return new Label
            {
                Text = texto,
                AutoSize = true,
                Margin = new Padding(6, 10, 3, 0)
            };
        }

        // -------------------------------------------- Consultas

        private void FrmHistorialCaja_Load(
            object sender, EventArgs e)
        {
            if (!ServicioCajaTurno.Puede_Ver_Historial(
                _usuario))
            {
                MessageBox.Show(
                    "Acceso no autorizado.",
                    "Historial de caja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            try
            {
                DataTable sedes =
                    _servicio.Cargar_Sedes(_usuario);

                DataRow todas = sedes.NewRow();

                todas["ID_Sede"] = "";
                todas["Nom_Sede"] = "Todas las sedes";

                sedes.Rows.InsertAt(todas, 0);

                cboSede.DisplayMember = "Nom_Sede";
                cboSede.ValueMember = "ID_Sede";
                cboSede.DataSource = sedes;

                dtpDesde.Value = DateTime.Today;
                dtpHasta.Value = DateTime.Today;

                Cargar_Historial();
            }
            catch (Exception ex)
            {
                Mostrar_Error(ex);
            }
        }

        private void btnAplicar_Click(
            object sender, EventArgs e)
        {
            Cargar_Historial();
        }

        private void btnHoy_Click(
            object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;

            Cargar_Historial();
        }

        private void btnHistorico_Click(
            object sender, EventArgs e)
        {
            dtpDesde.Value = dtpDesde.MinDate;
            dtpHasta.Value = DateTime.Today;

            Cargar_Historial();
        }

        private void Cargar_Historial()
        {
            try
            {
                string idSede =
                    cboSede.SelectedValue as string;

                DataTable datos =
                    _servicio.Cargar_Historial(
                        _usuario,
                        idSede,
                        dtpDesde.Value,
                        dtpHasta.Value);

                dgvHistorial.DataSource = datos;

                Configurar_Columnas();

                lblResumen.Text =
                    datos.Rows.Count + " turno(s) encontrados";
            }
            catch (Exception ex)
            {
                dgvHistorial.DataSource = null;
                lblResumen.Text = "Consulta no disponible";

                Mostrar_Error(ex);
            }
        }

        // -------------------------------------------- Formato

        private void Configurar_Columnas()
        {
            Configurar_Columna("Turno", "Turno", 65);
            Configurar_Columna("Sede", "Sede", 140);

            Configurar_Columna(
                "Estado", "Estado", 85);

            dgvHistorial.Columns["Estado"].DisplayIndex = 2;

            Configurar_Columna(
                "Apertura", "Fecha de apertura", 145,
                "dd/MM/yyyy HH:mm");

            Configurar_Columna(
                "Responsable_Apertura", "Abierto por", 180);

            Configurar_Columna(
                "Cierre", "Fecha de cierre", 145,
                "dd/MM/yyyy HH:mm");

            Configurar_Columna(
                "Responsable_Cierre", "Cerrado por", 180);

            Configurar_Columna(
                "Monto_Inicial", "Inicial (S/)", 105, "N2");

            Configurar_Columna(
                "Total_Ventas", "Ventas (S/)", 110, "N2");

            Configurar_Columna(
                "Total_Efectivo", "Efectivo (S/)", 110, "N2");

            Configurar_Columna(
                "Efectivo_Esperado", "Esperado (S/)", 115, "N2");

            Configurar_Columna(
                "Efectivo_Contado", "Contado (S/)", 110, "N2");

            Configurar_Columna(
                "Diferencia", "Diferencia (S/)", 120, "N2");

            Configurar_Columna(
                "Observacion_Apertura", "Obs. apertura", 200);

            Configurar_Columna(
                "Observacion_Cierre", "Obs. cierre", 200);
        }

        private void Configurar_Columna(
            string nombre,
            string encabezado,
            int ancho,
            string formato = "")
        {
            if (!dgvHistorial.Columns.Contains(nombre))
                return;

            DataGridViewColumn columna =
                dgvHistorial.Columns[nombre];

            columna.HeaderText = encabezado;
            columna.Width = ancho;

            columna.DefaultCellStyle.NullValue = "-";

            if (!string.IsNullOrEmpty(formato))
                columna.DefaultCellStyle.Format = formato;

            if (formato == "N2")
            {
                columna.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvHistorial_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (e.Value == null || e.Value == DBNull.Value)
                return;

            string columna =
                dgvHistorial.Columns[e.ColumnIndex].Name;

            if (columna == "Diferencia")
            {
                decimal diferencia =
                    Convert.ToDecimal(e.Value);

                e.CellStyle.ForeColor = diferencia < 0
                    ? Estilo.Rojo
                    : Estilo.Verde;

                e.CellStyle.Font = Estilo.FuenteNegrita;
            }

            if (columna == "Estado")
            {
                e.CellStyle.ForeColor =
                    e.Value.ToString() == "Abierta"
                        ? Estilo.Verde
                        : Estilo.GrisOscuro;

                e.CellStyle.Font = Estilo.FuenteNegrita;
            }
        }

        private void Mostrar_Error(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Historial de caja",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
