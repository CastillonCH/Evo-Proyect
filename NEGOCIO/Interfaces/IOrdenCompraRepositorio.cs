using System.Collections.Generic;
using System.Data;
using ENTIDADES;

namespace NEGOCIO
{
    public interface IOrdenCompraRepositorio
    {
        DataTable Cargar_Ordenes(string idSede, string estado);
        DataTable Cargar_Detalle_Orden(string idAbastecimiento);
        List<ENTIDAD_DETALLE_ABASTECIMIENTO> Sugerir_Insumos_Bajo_Minimo(string idSede);
        void Crear_Orden_Compra(ENTIDAD_ABASTECIMIENTO orden);
        void Marcar_Recibida(string idAbastecimiento);
        void Anular_Orden(string idAbastecimiento);
    }
}
