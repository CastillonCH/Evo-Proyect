using System.Data;
using ENTIDADES;

namespace NEGOCIO
{
    public interface IProveedorRepositorio
    {
        DataTable Cargar_Proveedores();
        void Insertar_Proveedor(ENTIDAD_PROVEEDOR proveedor);
        void Actualizar_Proveedor(ENTIDAD_PROVEEDOR proveedor);
        void Eliminar_Proveedor(string idProveedor);
    }
}
