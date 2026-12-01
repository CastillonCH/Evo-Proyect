using System;
using System.Collections.Generic;
using System.Data;
using ENTIDADES;

namespace NEGOCIO
{
    public class ServicioProveedorOrdenCompra
    {
        private readonly IProveedorOrdenCompraRepositorio _repositorio;

        public ServicioProveedorOrdenCompra(IProveedorOrdenCompraRepositorio repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        public DataTable Listar_Proveedores()
        {
            return _repositorio.Listar_Proveedores();
        }

        public void Guardar_Proveedor(ENTIDAD_PROVEEDOR proveedor)
        {
            if (proveedor == null)
                throw new ArgumentNullException(nameof(proveedor));
            if (string.IsNullOrWhiteSpace(proveedor.Nom_Proveedor))
                throw new ArgumentException("El nombre del proveedor es obligatorio.");

            proveedor.Nom_Proveedor = proveedor.Nom_Proveedor.Trim();
            proveedor.Dir_Proveedor = (proveedor.Dir_Proveedor ?? string.Empty).Trim();
            proveedor.Tel_Proveedor = (proveedor.Tel_Proveedor ?? string.Empty).Trim();
            proveedor.Email = (proveedor.Email ?? string.Empty).Trim();

            _repositorio.Guardar_Proveedor(proveedor);
        }

        public void Actualizar_Proveedor(ENTIDAD_PROVEEDOR proveedor)
        {
            if (proveedor == null)
                throw new ArgumentNullException(nameof(proveedor));
            if (string.IsNullOrWhiteSpace(proveedor.ID_Proveedor))
                throw new ArgumentException("Debe seleccionar un proveedor válido para actualizar.");
            if (string.IsNullOrWhiteSpace(proveedor.Nom_Proveedor))
                throw new ArgumentException("El nombre del proveedor es obligatorio.");

            proveedor.Nom_Proveedor = proveedor.Nom_Proveedor.Trim();
            proveedor.Dir_Proveedor = (proveedor.Dir_Proveedor ?? string.Empty).Trim();
            proveedor.Tel_Proveedor = (proveedor.Tel_Proveedor ?? string.Empty).Trim();
            proveedor.Email = (proveedor.Email ?? string.Empty).Trim();

            _repositorio.Actualizar_Proveedor(proveedor);
        }

        public void Eliminar_Proveedor(string idProveedor)
        {
            if (string.IsNullOrWhiteSpace(idProveedor))
                throw new ArgumentException("Debe seleccionar un proveedor para eliminar.");

            _repositorio.Eliminar_Proveedor(idProveedor.Trim());
        }

        public DataTable Listar_Insumos_Bajo_Stock(string idSede)
        {
            if (string.IsNullOrWhiteSpace(idSede))
                throw new ArgumentException("Debe seleccionar una sede.");

            return _repositorio.Listar_Insumos_Bajo_Stock(idSede.Trim());
        }

        public List<ENTIDAD_DETALLE_ABASTECIMIENTO> Calcular_Sugerencia_Orden(string idSede)
        {
            if (string.IsNullOrWhiteSpace(idSede))
                throw new ArgumentException("Debe seleccionar una sede.");

            return _repositorio.Calcular_Sugerencia_Orden(idSede.Trim());
        }

        public DataTable Listar_Ordenes_Compra(string idSede, string estado = null)
        {
            string sedeFiltro = string.IsNullOrWhiteSpace(idSede) ? null : idSede.Trim();
            string estadoFiltro = string.IsNullOrWhiteSpace(estado) || estado == "Todos" ? null : estado.Trim();
            return _repositorio.Listar_Ordenes_Compra(sedeFiltro, estadoFiltro);
        }

        public DataTable Obtener_Detalle_Orden(string idAbastecimiento)
        {
            if (string.IsNullOrWhiteSpace(idAbastecimiento))
                throw new ArgumentException("Debe seleccionar una orden de compra.");

            return _repositorio.Obtener_Detalle_Orden(idAbastecimiento.Trim());
        }

        public void Crear_Orden_Compra(ENTIDAD_ABASTECIMIENTO orden)
        {
            if (orden == null)
                throw new ArgumentNullException(nameof(orden));
            if (string.IsNullOrWhiteSpace(orden.ID_Sede))
                throw new ArgumentException("Debe seleccionar una sede para la orden de compra.");
            if (string.IsNullOrWhiteSpace(orden.ID_Proveedor))
                throw new ArgumentException("Debe seleccionar un proveedor para la orden de compra.");
            if (orden.Detalles == null || orden.Detalles.Count == 0)
                throw new ArgumentException("La orden de compra debe tener al menos un insumo.");

            foreach (ENTIDAD_DETALLE_ABASTECIMIENTO det in orden.Detalles)
            {
                if (string.IsNullOrWhiteSpace(det.ID_Insumo))
                    throw new ArgumentException("Todos los ítems de la orden deben tener un insumo válido.");
                if (det.Cantidad <= 0)
                    throw new ArgumentException("La cantidad de cada insumo debe ser mayor a cero.");
                if (det.Precio_Unitario < 0)
                    throw new ArgumentException("El precio unitario no puede ser negativo.");
            }

            orden.Estado = "Pendiente";
            if (orden.Fecha_Abastecimiento == default(DateTime))
                orden.Fecha_Abastecimiento = DateTime.Now;

            _repositorio.Crear_Orden_Compra(orden);
        }

        public void Marcar_Orden_Recibida(string idAbastecimiento)
        {
            if (string.IsNullOrWhiteSpace(idAbastecimiento))
                throw new ArgumentException("Debe seleccionar una orden de compra para marcar como recibida.");

            _repositorio.Marcar_Orden_Recibida(idAbastecimiento.Trim());
        }
    }
}
