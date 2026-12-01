
using System.Collections.Generic;
using System.Linq;

namespace ENTIDADES
{
    // Ventas agrupadas por metodo de pago
    public class ENTIDAD_PAGO_CAJA
    {
        public string ID_Metodo_Pago { get; set; }
        public string Nom_Metodo_Pago { get; set; }
        public int Cantidad_Ventas { get; set; }
        public decimal Importe { get; set; }
        public bool Es_Efectivo { get; set; }
    }

    // Resumen del movimiento de caja durante un turno
    public class ENTIDAD_RESUMEN_CAJA
    {
        public ENTIDAD_CAJA_TURNO Turno { get; set; }

        public List<ENTIDAD_PAGO_CAJA> Pagos { get; set; }
            = new List<ENTIDAD_PAGO_CAJA>();

        public int Cantidad_Ventas
        {
            get { return Pagos.Sum(p => p.Cantidad_Ventas); }
        }

        public decimal Total_Ventas
        {
            get { return Pagos.Sum(p => p.Importe); }
        }

        public decimal Total_Efectivo
        {
            get
            {
                return Pagos.Where(p => p.Es_Efectivo)
                            .Sum(p => p.Importe);
            }
        }

        public decimal Efectivo_Esperado
        {
            get
            {
                return Turno.Monto_Inicial + Total_Efectivo;
            }
        }
    }
}
