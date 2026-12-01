using System.Collections.Generic;
using System.Data;
using ENTIDADES;

namespace NEGOCIO
{
    public interface IProveedorOrdenCompraRepositorio
    {
        DataTable Listar_Proveedores();
        void Guardar_Proveedor(ENTIDAD_PROVEEDOR proveedor);
        void Actualizar_Proveedor(ENTIDAD_PROVEEDOR proveedor);
        void Eliminar_Proveedor(string idProveedor);

        DataTable Listar_Insumos_Bajo_Stock(string idSede);
        DataTable Listar_Ordenes_Compra(string idSede, string estado);
        DataTable Obtener_Detalle_Orden(string idAbastecimiento);

        void Crear_Orden_Compra(ENTIDAD_ABASTECIMIENTO orden);
        void Marcar_Orden_Recibida(string idAbastecimiento);

        List<ENTIDAD_DETALLE_ABASTECIMIENTO> Calcular_Sugerencia_Orden(string idSede);
    }
}
