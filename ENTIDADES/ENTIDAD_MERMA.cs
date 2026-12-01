using System;

namespace ENTIDADES
{
    // Registro de pérdida o merma de un insumo en una sede
    public class ENTIDAD_MERMA
    {
        public string ID_Merma { get; set; }
        public DateTime Fecha_Merma { get; set; } = DateTime.Now;
        public string ID_Sede { get; set; }
        public string Nom_Sede { get; set; }
        public string ID_Insumo { get; set; }
        public string Nom_Insumo { get; set; }
        public string Unidad { get; set; }
        public decimal Cantidad { get; set; }
        public string Motivo { get; set; }
        public string Comentario { get; set; }
        public int? ID_Usuario { get; set; }
    }
}