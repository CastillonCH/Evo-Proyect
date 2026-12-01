using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using ENTIDADES;
using NEGOCIO;

namespace RESTAURANTEFINAL
{
    // Pantalla del salón (la ve el cliente): números de pedido "En preparación" y "¡Listo, acérquese!".
    // Usa los mismos pedidos y estados que la Cocina; cuando el pedido se entrega desaparece solo.
    public partial class FrmPedidosListos : Form
    {
        private readonly IPedidoRepositorio _pedidos;
        private readonly ENTIDAD_USUARIO _usuario;

        // Pedidos que ya estaban en "Listo" en la actualización anterior (para detectar los nuevos)
        private HashSet<string> _listosAnteriores = new HashSet<string>();
        private bool _primeraCarga = true;

        // SOLID: DIP – la pantalla solo conoce IPedidoRepositorio (el mismo contrato que usa Cocina)
        public FrmPedidosListos(IPedidoRepositorio pedidos, ENTIDAD_USUARIO usuario)
        {
            InitializeComponent();
            _pedidos = pedidos;
            _usuario = usuario;
        }

        private void FrmPedidosListos_Load(object sender, EventArgs e)
        {
            Refrescar();
            timerRefresco.Start();
        }

        private void timerRefresco_Tick(object sender, EventArgs e)
        {
            Refrescar();
        }

        // F11 pone o quita la pantalla completa (para el televisor del salón); Esc la quita
        private void FrmPedidosListos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
                Pantalla_Completa(FormBorderStyle != FormBorderStyle.None);
            else if (e.KeyCode == Keys.Escape)
                Pantalla_Completa(false);
        }

        private void Pantalla_Completa(bool activar)
        {
            // Se pasa por Normal para que Windows recalcule el tamaño sin bordes
            WindowState = FormWindowState.Normal;
            FormBorderStyle = activar ? FormBorderStyle.None : FormBorderStyle.Sizable;
            WindowState = FormWindowState.Maximized;
        }

        private void Refrescar()
        {
            List<ENTIDAD_PEDIDO_COCINA> pedidos;
            try
            {
                pedidos = _pedidos.Cargar_Pedidos_Cocina(_usuario.ID_Sede, DateTime.Today);
            }
            catch (Exception ex)
            {
                timerRefresco.Stop();   // evita repetir el mensaje cada pocos segundos
                MessageBox.Show("Error al cargar los pedidos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Para el cliente "Pendiente" y "En preparación" son lo mismo: su pedido aún no está listo
            List<string> enPreparacion = pedidos
                .Where(p => p.Estado_Pedido == EstadosPedido.PENDIENTE || p.Estado_Pedido == EstadosPedido.EN_PREPARACION)
                .OrderBy(p => p.Fec_Pedido)
                .Select(p => p.ID_Pedido)
                .ToList();

            List<string> listos = pedidos
                .Where(p => p.Estado_Pedido == EstadosPedido.LISTO)
                .OrderBy(p => p.Fec_Pedido)
                .Select(p => p.ID_Pedido)
                .ToList();

            // Los que acaban de pasar a "Listo" se resaltan en naranja y suena un aviso
            // (en la primera carga no, para que no suene por pedidos que ya estaban listos)
            HashSet<string> nuevos = _primeraCarga
                ? new HashSet<string>()
                : new HashSet<string>(listos.Where(id => !_listosAnteriores.Contains(id)));
            if (nuevos.Count > 0)
                SystemSounds.Exclamation.Play();
            _listosAnteriores = new HashSet<string>(listos);
            _primeraCarga = false;

            Llenar_Columna(flpPreparacion, enPreparacion, Color.White, Estilo.Negro, new HashSet<string>());
            Llenar_Columna(flpListo, listos, Estilo.Verde, Color.White, nuevos);

            lblPreparacion.Text = "En preparación (" + enPreparacion.Count + ")";
            lblListo.Text = "¡Listo, acérquese! (" + listos.Count + ")";
            lblHora.Text = DateTime.Now.ToString("HH:mm");
            lblActualizado.Text = "Actualizado: " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void Llenar_Columna(FlowLayoutPanel columna, List<string> numeros, Color fondo, Color letra, HashSet<string> resaltados)
        {
            columna.SuspendLayout();
            foreach (Control numero in columna.Controls.Cast<Control>().ToList())
                numero.Dispose();
            foreach (string idPedido in numeros)
            {
                bool nuevo = resaltados.Contains(idPedido);
                columna.Controls.Add(Crear_Numero(idPedido, nuevo ? Estilo.Acento : fondo, nuevo ? Estilo.Negro : letra));
            }
            columna.ResumeLayout();
        }

        // Número de pedido en grande, para leerlo desde lejos
        private Label Crear_Numero(string idPedido, Color fondo, Color letra)
        {
            return new Label
            {
                AutoSize = false,
                Size = new Size(240, 100),
                Margin = new Padding(10),
                BackColor = fondo,
                ForeColor = letra,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 34F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = idPedido
            };
        }
    }
}
