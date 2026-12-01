using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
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

        private void FrmPedidosListos_KeyDown(object sender, KeyEventArgs e)
        {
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

            Llenar_Columna(flpPreparacion, enPreparacion, Color.White, Estilo.Negro);
            Llenar_Columna(flpListo, listos, Estilo.Verde, Color.White);

            lblPreparacion.Text = "En preparación (" + enPreparacion.Count + ")";
            lblListo.Text = "¡Listo, acérquese! (" + listos.Count + ")";
            lblHora.Text = DateTime.Now.ToString("HH:mm");
            lblActualizado.Text = "Actualizado: " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void Llenar_Columna(FlowLayoutPanel columna, List<string> numeros, Color fondo, Color letra)
        {
            columna.SuspendLayout();
            foreach (Control numero in columna.Controls.Cast<Control>().ToList())
                numero.Dispose();
            foreach (string idPedido in numeros)
                columna.Controls.Add(Crear_Numero(idPedido, fondo, letra));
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
