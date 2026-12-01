using System;
using System.Data;
using ENTIDADES;

namespace NEGOCIO
{
    // SOLID: DIP - ServicioCajaTurno depende de este contrato
    // y no directamente de SQL Server.
    public interface ICajaTurnoRepositorio
    {
        // null si no existe una caja abierta en la sede
        ENTIDAD_CAJA_TURNO Obtener_Turno_Abierto(string idSede);

        // Devuelve el turno abierto con su resumen de ventas
        ENTIDAD_RESUMEN_CAJA Cargar_Resumen(string idSede);

        // Devuelve el identificador del turno generado
        int Abrir(ENTIDAD_CAJA_TURNO turno);

        // Guarda el cuadre definitivo dentro de una transaccion
        bool Cerrar(
            int idTurno,
            string idSede,
            int idUsuario,
            decimal efectivoContado,
            string observacion,
            decimal totalVentasEsperado,
            decimal totalEfectivoEsperado);

        DataTable Cargar_Sedes();

        DataTable Cargar_Historial(
            string idSede, DateTime desde, DateTime hasta);
    }
}
