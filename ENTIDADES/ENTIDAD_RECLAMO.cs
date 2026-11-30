using System;
using System.Collections.Generic;

namespace ENTIDADES
{
    // Hoja del Libro de Reclamaciones (tabla Queja)
    public class ENTIDAD_RECLAMO
    {
        public string ID_Reclamo { get; set; }
        public DateTime Fec_Registro { get; set; } = DateTime.Now;
        public string Tipo { get; set; }                  // Reclamo / Queja
        public string Estado { get; set; }                // Pendiente / Atendido
        public string ID_Venta { get; set; }
        public string Nom_Sede { get; set; }
        public string ID_Detalle_Venta { get; set; }      // null = sobre toda la compra
        public string Producto { get; set; }
        public string Nom_Consumidor { get; set; }
        public string Doc_Consumidor { get; set; }
        public string Contacto_Consumidor { get; set; }
        public string Detalle { get; set; }
        public string Pedido_Consumidor { get; set; }
        public string Respuesta { get; set; }
        public DateTime? Fec_Respuesta { get; set; }

        // Calculados en NEGOCIO (no se guardan)
        public int Dias_Habiles { get; set; }
        public bool Vencido { get; set; }
    }

    // Venta buscada por el código que figura en el comprobante (venta o pedido)
    public class ENTIDAD_VENTA_RECLAMO
    {
        public string ID_Venta { get; set; }
        public string ID_Pedido { get; set; }
        public DateTime Fec_Venta { get; set; }
        public decimal Monto_Total { get; set; }
        public string Tipo_Comprobante { get; set; }
        public string Nom_Sede { get; set; }
        public string Cliente { get; set; }
        public string Contacto { get; set; }
        public bool Es_Cliente_Varios { get; set; }
        public List<ENTIDAD_PRODUCTO_VENDIDO> Productos { get; set; } = new List<ENTIDAD_PRODUCTO_VENDIDO>();
    }

    public class ENTIDAD_PRODUCTO_VENDIDO
    {
        public string ID_Detalle_Venta { get; set; }
        public string Nom_Plato { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }

        // Sin ID_Detalle_Venta es la opción "toda la compra"
        public string Descripcion
        {
            get
            {
                if (ID_Detalle_Venta == null)
                    return Nom_Plato;
                return Cantidad + " x " + Nom_Plato + "  (S/ " + Precio.ToString("N2") + ")";
            }
        }
    }
}
