using System.Collections.Generic;
using System.Data;
using ENTIDADES;

namespace NEGOCIO
{
    // SOLID: DIP – ServicioReclamos depende de este contrato, no de SQL Server
    public interface IReclamoRepositorio
    {
        DataTable Cargar_Sedes();

        // null si no existe una venta con ese código de venta o de pedido
        ENTIDAD_VENTA_RECLAMO Buscar_Venta(string codigo);

        // Devuelve el código generado (LR00001, LR00002, ...)
        string Registrar(ENTIDAD_RECLAMO reclamo);

        // idSede o estado = null significa "todos"
        List<ENTIDAD_RECLAMO> Cargar_Reclamos(string idSede, string estado);

        // false si el reclamo ya no estaba pendiente
        bool Responder(string idReclamo, string respuesta);
    }
}
