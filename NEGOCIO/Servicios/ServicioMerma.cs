using System;
using System.Collections.Generic;
using System.Data;
using ENTIDADES;

namespace NEGOCIO
{
    public class ServicioMerma
    {
        private readonly IMermaRepositorio _mermaRepo;
        private readonly IInventarioRepositorio _inventarioRepo;

        public ServicioMerma(IMermaRepositorio mermaRepo, IInventarioRepositorio inventarioRepo)
        {
            _mermaRepo = mermaRepo ?? throw new ArgumentNullException(nameof(mermaRepo));
            _inventarioRepo = inventarioRepo ?? throw new ArgumentNullException(nameof(inventarioRepo));
        }

        public DataTable Cargar_Mermas(string idSede)
        {
            return _mermaRepo.Cargar_Mermas(idSede);
        }

        public List<ENTIDAD_MERMA> Listar_Mermas(string idSede)
        {
            return _mermaRepo.Listar_Mermas(idSede);
        }

        public string Registrar_Merma(ENTIDAD_MERMA merma)
        {
            if (merma == null)
                throw new ArgumentNullException(nameof(merma));

            if (string.IsNullOrWhiteSpace(merma.ID_Sede))
                throw new ArgumentException("Debe seleccionar una sede.");

            if (string.IsNullOrWhiteSpace(merma.ID_Insumo))
                throw new ArgumentException("Debe seleccionar un insumo.");

            if (merma.Cantidad <= 0)
                throw new ArgumentException("La cantidad mermada debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(merma.Motivo))
                throw new ArgumentException("Debe indicar el motivo de la merma.");

            decimal stockActual = _inventarioRepo.Obtener_Stock(merma.ID_Sede, merma.ID_Insumo);
            if (merma.Cantidad > stockActual)
                throw new InvalidOperationException($"La cantidad ({merma.Cantidad}) supera el stock disponible ({stockActual}) en la sede.");

            return _mermaRepo.Registrar_Merma(merma);
        }
    }
}