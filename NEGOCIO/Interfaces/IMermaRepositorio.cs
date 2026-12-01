using System.Collections.Generic;
using System.Data;
using ENTIDADES;

namespace NEGOCIO
{
    public interface IMermaRepositorio
    {
        DataTable Cargar_Mermas(string idSede);
        List<ENTIDAD_MERMA> Listar_Mermas(string idSede);
        string Registrar_Merma(ENTIDAD_MERMA merma);
    }
}