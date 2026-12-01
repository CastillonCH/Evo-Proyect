using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ENTIDADES;

namespace NEGOCIO
{
    // SOLID: SRP – Mantenimiento de proveedores y ciclo completo de órdenes de compra.
    // SOLID: DIP – Recibe repositorios por constructor.
    public class ServicioCompras
    {
        private readonly IProveedorRepositorio _proveedores;
        private readonly IOrdenCompraRepositorio _ordenes;
        private readonly IInventarioRepositorio _inventario;

        public ServicioCompras(IProveedorRepositorio proveedores,
                               IOrdenCompraRepositorio ordenes,
                               IInventarioRepositorio inventario)
        {
            _proveedores = proveedores;
            _ordenes = ordenes;
            _inventario = inventario;
        }

        // ==================== CATÁLOGOS ====================
        public DataTable Cargar_Sedes() { return _inventario.Cargar_Sedes(); }
        public DataTable Cargar_Insumos() { return _inventario.Cargar_Insumos(); }
        public int Contar_Stock_Bajo(string idSede) { return _inventario.Contar_Stock_Bajo(idSede); }

        // ==================== PROVEEDORES ====================
        public DataTable Cargar_Proveedores()
        {
            return _proveedores.Cargar_Proveedores();
        }

        public void Guardar_Proveedor(ENTIDAD_PROVEEDOR proveedor)
        {
            if (proveedor == null)
                throw new InvalidOperationException("Datos del proveedor no válidos.");
            if (string.IsNullOrWhiteSpace(proveedor.Nom_Proveedor))
                throw new InvalidOperationException("Ingrese el nombre o razón social del proveedor.");

            proveedor.Nom_Proveedor = proveedor.Nom_Proveedor.Trim();
            proveedor.Dir_Proveedor = string.IsNullOrWhiteSpace(proveedor.Dir_Proveedor) ? null : proveedor.Dir_Proveedor.Trim();
            proveedor.Tel_Proveedor = string.IsNullOrWhiteSpace(proveedor.Tel_Proveedor) ? null : proveedor.Tel_Proveedor.Trim();
            proveedor.Email = string.IsNullOrWhiteSpace(proveedor.Email) ? null : proveedor.Email.Trim();

            if (proveedor.Nom_Proveedor.Length > 50)
                throw new InvalidOperationException("El nombre del proveedor no puede superar 50 caracteres.");
            if (proveedor.Dir_Proveedor != null && proveedor.Dir_Proveedor.Length > 100)
                throw new InvalidOperationException("La dirección no puede superar 100 caracteres.");
            if (proveedor.Tel_Proveedor != null && proveedor.Tel_Proveedor.Length > 20)
                throw new InvalidOperationException("El teléfono no puede superar 20 caracteres.");
            if (proveedor.Email != null && proveedor.Email.Length > 50)
                throw new InvalidOperationException("El correo no puede superar 50 caracteres.");

            if (string.IsNullOrWhiteSpace(proveedor.ID_Proveedor))
                _proveedores.Insertar_Proveedor(proveedor);
            else
                _proveedores.Actualizar_Proveedor(proveedor);
        }

        public void Eliminar_Proveedor(string idProveedor)
        {
            if (string.IsNullOrWhiteSpace(idProveedor))
                throw new InvalidOperationException("Seleccione un proveedor para eliminar.");
            _proveedores.Eliminar_Proveedor(idProveedor);
        }

        // ==================== ÓRDENES DE COMPRA ====================
        public DataTable Cargar_Ordenes(string idSede, string estado)
        {
            return _ordenes.Cargar_Ordenes(idSede, estado);
        }

        public DataTable Cargar_Detalle_Orden(string idAbastecimiento)
        {
            return _ordenes.Cargar_Detalle_Orden(idAbastecimiento);
        }

        public List<ENTIDAD_DETALLE_ABASTECIMIENTO> Sugerir_Insumos_Bajo_Minimo(string idSede)
        {
            if (string.IsNullOrWhiteSpace(idSede))
                return new List<ENTIDAD_DETALLE_ABASTECIMIENTO>();
            return _ordenes.Sugerir_Insumos_Bajo_Minimo(idSede);
        }

        public void Crear_Orden_Compra(ENTIDAD_ABASTECIMIENTO orden)
        {
            if (orden == null)
                throw new InvalidOperationException("Orden de compra no válida.");
            if (string.IsNullOrWhiteSpace(orden.ID_Sede))
                throw new InvalidOperationException("Seleccione la sede.");
            if (string.IsNullOrWhiteSpace(orden.ID_Proveedor))
                throw new InvalidOperationException("Seleccione el proveedor.");
            if (orden.Detalles == null || orden.Detalles.Count == 0)
                throw new InvalidOperationException("Agregue al menos un insumo a la orden de compra.");
            if (orden.Detalles.Any(d => d.Cantidad <= 0 || d.Precio_Unitario < 0))
                throw new InvalidOperationException("Las cantidades deben ser mayores a cero y los precios no pueden ser negativos.");

            orden.Estado = "Pendiente";
            orden.Fecha_Abastecimiento = DateTime.Now;
            _ordenes.Crear_Orden_Compra(orden);
        }

        public void Marcar_Recibida(string idAbastecimiento)
        {
            if (string.IsNullOrWhiteSpace(idAbastecimiento))
                throw new InvalidOperationException("Seleccione una orden de compra.");
            _ordenes.Marcar_Recibida(idAbastecimiento);
        }

        public void Anular_Orden(string idAbastecimiento)
        {
            if (string.IsNullOrWhiteSpace(idAbastecimiento))
                throw new InvalidOperationException("Seleccione una orden de compra.");
            _ordenes.Anular_Orden(idAbastecimiento);
        }
    }
}
