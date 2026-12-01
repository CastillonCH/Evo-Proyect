
using System;

namespace ENTIDADES
{
    // Registro de apertura y cierre de caja por sede
    public class ENTIDAD_CAJA_TURNO
    {
        public int ID_Caja_Turno { get; set; }
        public string ID_Sede { get; set; }
        public int ID_Usuario_Apertura { get; set; }
        public int? ID_Usuario_Cierre { get; set; }

        public DateTime Fec_Apertura { get; set; }
        public DateTime? Fec_Cierre { get; set; }

        public decimal Monto_Inicial { get; set; }
        public decimal? Total_Ventas { get; set; }
        public decimal? Total_Efectivo { get; set; }
        public decimal? Efectivo_Contado { get; set; }

        // Calculados por SQL Server
        public decimal? Efectivo_Esperado { get; set; }
        public decimal? Diferencia { get; set; }

        public string Estado { get; set; }
        public string Observacion_Apertura { get; set; }
        public string Observacion_Cierre { get; set; }
    }
}
