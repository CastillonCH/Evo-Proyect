using System;
using System.Drawing;
using System.Windows.Forms;
using ENTIDADES;

namespace RESTAURANTEFINAL
{
    public partial class FrmPrincipal : Form
    {
        private const string ADMINISTRADOR = "Administrador";
        private const string CAJERO = "Cajero";
        private const string COCINA = "Cocina";

        private readonly ENTIDAD_USUARIO _usuario;
        private readonly FabricaServicios _fabrica;
        private Form _formularioActual;
        private Button _botonActivo;
        private Color _colorBotonActivo;
        private Button _btnMermas;
        private Button _btnProveedoresCompras;

        // true cuando el usuario presiona "Cerrar sesión" (Program.cs vuelve a mostrar el login)
        public bool Cerrar_Sesion_Solicitado { get; private set; }

        public FrmPrincipal(ENTIDAD_USUARIO usuario, FabricaServicios fabrica)
        {
            InitializeComponent();
            _usuario = usuario;
            _fabrica = fabrica;
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = _usuario.Nombre_Empleado + "  ·  " + _usuario.Perfil + "  ·  " + _usuario.Nom_Sede;
            timerReloj_Tick(null, EventArgs.Empty);
            Configurar_Menu();

            // Cada perfil empieza en su pantalla principal
            if (_usuario.Perfil == CAJERO)
                btnCajaTurno.PerformClick();
            else if (_usuario.Perfil == COCINA)
                btnCocina.PerformClick();
            else
            {
                Mostrar_Alerta_Stock();
                btnReportes.PerformClick();
            }
        }

        // Menú según el perfil del usuario
        private void Configurar_Menu()
        {
            bool admin = _usuario.Perfil == ADMINISTRADOR;
            bool cajero = _usuario.Perfil == CAJERO;
            bool cocina = _usuario.Perfil == COCINA;

            btnCaja.Visible = admin || cajero;
            btnCajaTurno.Visible = admin || cajero;
            btnClientes.Visible = admin || cajero;
            btnReclamaciones.Visible = admin || cajero;
            btnCocina.Visible = admin || cocina;
            btnInventario.Visible = admin;
            btnReportes.Visible = admin;
            btnAdministracion.Visible = admin;

            Asegurar_Boton_Mermas(admin);
            Asegurar_Boton_Proveedores_Compras(admin);
        }

        private void Asegurar_Boton_Mermas(bool visible)
        {
            if (_btnMermas == null && btnInventario.Parent != null)
            {
                int nuevoTop = btnInventario.Top + btnInventario.Height;

                _btnMermas = new Button
                {
                    Name = "btnMermas",
                    Text = "Control de mermas",
                    Left = btnInventario.Left,
                    Top = nuevoTop,
                    Width = btnInventario.Width,
                    Height = btnInventario.Height,
                    FlatStyle = btnInventario.FlatStyle,
                    Font = btnInventario.Font,
                    BackColor = btnInventario.BackColor,
                    ForeColor = btnInventario.ForeColor,
                    TextAlign = btnInventario.TextAlign,
                    Padding = btnInventario.Padding,
                    UseVisualStyleBackColor = false
                };
                _btnMermas.FlatAppearance.BorderSize = 0;
                _btnMermas.Click += btnMermas_Click;

                btnInventario.Parent.Controls.Add(_btnMermas);

                int desplazamiento = _btnMermas.Height;
                foreach (Control ctrl in btnInventario.Parent.Controls)
                {
                    if (ctrl != _btnMermas && ctrl != btnInventario && ctrl.Top >= nuevoTop)
                    {
                        ctrl.Top += desplazamiento;
                    }
                }
            }

            if (_btnMermas != null)
                _btnMermas.Visible = visible;
        }

        private void Mostrar_Alerta_Stock()
        {
            try
            {
                int bajos = _fabrica.Inventario.Contar_Stock_Bajo(null);
                lblAlerta.Visible = bajos > 0;
                lblAlerta.Text = "⚠ " + bajos + " insumo(s) bajo el mínimo";
            }
            catch (Exception)
            {
                lblAlerta.Visible = false;   // la alerta es informativa: si falla no se interrumpe el inicio
            }
        }

        // Abre la pantalla DENTRO del panel derecho (no como ventana suelta)
        private void Abrir_Formulario(Form formulario, string titulo, Button boton)
        {
            if (_formularioActual != null)
                _formularioActual.Close();

            pnlContenido.Controls.Clear();
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(formulario);
            formulario.Show();

            _formularioActual = formulario;
            lblTituloPantalla.Text = titulo;
            Marcar_Boton(boton);
        }

        private void Marcar_Boton(Button boton)
        {
            if (_botonActivo != null)
            {
                _botonActivo.BackColor = _colorBotonActivo;
                _botonActivo.ForeColor = Color.White;
            }
            _botonActivo = boton;
            _colorBotonActivo = boton.BackColor;
            _botonActivo.BackColor = Estilo.Acento;
            _botonActivo.ForeColor = Estilo.Negro;
        }

        private void btnCaja_Click(object sender, EventArgs e)
        {
            FrmCaja caja = new FrmCaja(_fabrica.Productos, _fabrica.Clientes, _fabrica.Crear_Servicio_Venta(),
                                       _fabrica.Comprobantes(), _usuario);
            Abrir_Formulario(caja, "Caja", btnCaja);
        }

        private void btnCajaTurno_Click(object sender, EventArgs e)
        {
            if (_usuario.Perfil != ADMINISTRADOR &&
                _usuario.Perfil != CAJERO)
                return;

            FrmCajaTurno cajaTurno = new FrmCajaTurno(_fabrica.Crear_Servicio_Caja_Turno(), _usuario);

            Abrir_Formulario(cajaTurno, "Control de caja", btnCajaTurno);
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            Abrir_Formulario(new Cliente(_fabrica.Clientes), "Clientes", btnClientes);
        }

        private void btnReclamaciones_Click(object sender, EventArgs e)
        {
            FrmReclamaciones reclamaciones = new FrmReclamaciones(_fabrica.Crear_Servicio_Reclamos(), _usuario);
            Abrir_Formulario(reclamaciones, "Libro de Reclamaciones", btnReclamaciones);
        }

        private void btnCocina_Click(object sender, EventArgs e)
        {
            Abrir_Formulario(new FrmCocina(_fabrica.Pedidos, _usuario), "Cocina", btnCocina);
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            FrmInventario inventario = new FrmInventario(_fabrica.Crear_Servicio_Inventario(), _fabrica.Productos, _usuario);
            Abrir_Formulario(inventario, "Inventario", btnInventario);
        }

        private void Asegurar_Boton_Proveedores_Compras(bool visible)
        {
            Control referencia = (Control)_btnMermas ?? btnInventario;
            if (_btnProveedoresCompras == null && referencia != null && referencia.Parent != null)
            {
                int nuevoTop = referencia.Top + referencia.Height;

                _btnProveedoresCompras = new Button
                {
                    Name = "btnProveedoresCompras",
                    Text = "Proveedores y compras",
                    Left = referencia.Left,
                    Top = nuevoTop,
                    Width = referencia.Width,
                    Height = referencia.Height,
                    FlatStyle = btnInventario.FlatStyle,
                    Font = btnInventario.Font,
                    BackColor = btnInventario.BackColor,
                    ForeColor = btnInventario.ForeColor,
                    TextAlign = btnInventario.TextAlign,
                    Padding = btnInventario.Padding,
                    UseVisualStyleBackColor = false
                };
                _btnProveedoresCompras.FlatAppearance.BorderSize = 0;
                _btnProveedoresCompras.Click += btnProveedoresCompras_Click;

                referencia.Parent.Controls.Add(_btnProveedoresCompras);

                int desplazamiento = _btnProveedoresCompras.Height;
                foreach (Control ctrl in referencia.Parent.Controls)
                {
                    if (ctrl != _btnProveedoresCompras && ctrl != _btnMermas && ctrl != btnInventario && ctrl.Top >= nuevoTop)
                    {
                        ctrl.Top += desplazamiento;
                    }
                }
            }

            if (_btnProveedoresCompras != null)
                _btnProveedoresCompras.Visible = visible;
        }

        private void btnProveedoresCompras_Click(object sender, EventArgs e)
        {
            FrmProveedorOrdenCompra form = new FrmProveedorOrdenCompra(
                _fabrica.Crear_Servicio_Proveedor_Orden_Compra(),
                _fabrica.Crear_Servicio_Inventario(),
                _usuario);
            Abrir_Formulario(form, "Proveedores y órdenes de compra", _btnProveedoresCompras);
        }

        private void btnMermas_Click(object sender, EventArgs e)
        {
            FrmMerma merma = new FrmMerma(_fabrica.Crear_Servicio_Merma(),
                                          _fabrica.Crear_Servicio_Inventario(),
                                          _fabrica.Inventario,
                                          _usuario);
            Abrir_Formulario(merma, "Control de mermas", _btnMermas);
        }

        private void lblAlerta_Click(object sender, EventArgs e)
        {
            btnInventario.PerformClick();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FrmReportes reportes = new FrmReportes(_fabrica.Reportes, _fabrica.Crear_Servicio_Inventario());
            Abrir_Formulario(reportes, "Reportes", btnReportes);
        }

        // Muestra u oculta el submenú de Administración
        private void btnAdministracion_Click(object sender, EventArgs e)
        {
            bool mostrar = !btnProductos.Visible;
            btnProductos.Visible = mostrar;
            btnRecetas.Visible = mostrar;
            btnInsumos.Visible = mostrar;
            btnEmpleados.Visible = mostrar;
            btnSedesRoles.Visible = mostrar;
            btnAdministracion.Text = mostrar ? "Administración  ▴" : "Administración  ▾";
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            FrmPestanas pestanas = new FrmPestanas();
            pestanas.Agregar_Pestana("Productos", new Plato());
            pestanas.Agregar_Pestana("Promociones", new Promocion());
            Abrir_Formulario(pestanas, "Productos y Promociones", btnProductos);
        }

        private void btnRecetas_Click(object sender, EventArgs e)
        {
            Abrir_Formulario(new Plato_Insumo(), "Recetas", btnRecetas);
        }

        private void btnInsumos_Click(object sender, EventArgs e)
        {
            Abrir_Formulario(new Insumo(), "Insumos", btnInsumos);
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            Abrir_Formulario(new Empleado(), "Empleados", btnEmpleados);
        }

        private void btnSedesRoles_Click(object sender, EventArgs e)
        {
            FrmPestanas pestanas = new FrmPestanas();
            pestanas.Agregar_Pestana("Sedes", new Sede());
            pestanas.Agregar_Pestana("Roles", new Rol());
            Abrir_Formulario(pestanas, "Sedes y Roles", btnSedesRoles);
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Cerrar_Sesion_Solicitado = true;
            Close();
        }

        private void timerReloj_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToLongTimeString();
            lblFecha.Text = DateTime.Now.ToLongDateString();
        }
    }
}
