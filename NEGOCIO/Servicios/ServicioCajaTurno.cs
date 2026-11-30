
using System;
using ENTIDADES;

namespace NEGOCIO
{
    public static class EstadosCajaTurno
    {
        public const string ABIERTA = "Abierta";
        public const string CERRADA = "Cerrada";
    }

    // SOLID: SRP - Reglas de apertura y cierre de caja.
    // SOLID: DIP - Depende de ICajaTurnoRepositorio.
    public class ServicioCajaTurno
    {
        private const string ADMINISTRADOR = "Administrador";
        private const string CAJERO = "Cajero";

        private const decimal MONTO_MAXIMO = 9999999999.99m;

        private readonly ICajaTurnoRepositorio _repositorio;

        public ServicioCajaTurno(ICajaTurnoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public static bool Puede_Operar(ENTIDAD_USUARIO usuario)
        {
            return usuario != null
                && usuario.Activo
                && (usuario.Perfil == ADMINISTRADOR
                    || usuario.Perfil == CAJERO)
                && !string.IsNullOrWhiteSpace(usuario.ID_Sede);
        }

        public ENTIDAD_CAJA_TURNO Obtener_Turno_Abierto(
            ENTIDAD_USUARIO usuario)
        {
            Validar_Usuario(usuario);

            return _repositorio.Obtener_Turno_Abierto(
                usuario.ID_Sede);
        }

        public ENTIDAD_RESUMEN_CAJA Cargar_Resumen(
            ENTIDAD_USUARIO usuario)
        {
            Validar_Usuario(usuario);

            return _repositorio.Cargar_Resumen(usuario.ID_Sede);
        }

        public int Abrir(ENTIDAD_USUARIO usuario,
            decimal montoInicial, string observacion)
        {
            Validar_Usuario(usuario);

            Validar_Monto(montoInicial, "monto inicial");

            observacion = Validar_Observacion(observacion);

            if (_repositorio.Obtener_Turno_Abierto(
                usuario.ID_Sede) != null)
            {
                throw new InvalidOperationException(
                    "La sede ya tiene una caja abierta.");
            }

            ENTIDAD_CAJA_TURNO turno = new ENTIDAD_CAJA_TURNO
            {
                ID_Sede = usuario.ID_Sede,
                ID_Usuario_Apertura = usuario.ID_Usuario,
                Monto_Inicial = montoInicial,
                Estado = EstadosCajaTurno.ABIERTA,
                Observacion_Apertura = observacion
            };

            return _repositorio.Abrir(turno);
        }

        public void Cerrar(ENTIDAD_USUARIO usuario,
            int idTurno, decimal efectivoContado,
            string observacion)
        {
            Validar_Usuario(usuario);

            Validar_Monto(efectivoContado, "efectivo contado");

            observacion = Validar_Observacion(observacion);

            if (idTurno <= 0)
                throw new InvalidOperationException(
                    "No existe un turno de caja valido.");

            ENTIDAD_CAJA_TURNO turno =
                _repositorio.Obtener_Turno_Abierto(
                    usuario.ID_Sede);

            if (turno == null || turno.ID_Caja_Turno != idTurno)
                throw new InvalidOperationException(
                    "El turno de caja ya no se encuentra abierto.");

            if (!_repositorio.Cerrar(
                idTurno,
                usuario.ID_Sede,
                usuario.ID_Usuario,
                efectivoContado,
                observacion))
            {
                throw new InvalidOperationException(
                    "La caja ya fue cerrada por otro usuario.");
            }
        }

        // Positivo = sobrante; negativo = faltante
        public static decimal Calcular_Diferencia(
            decimal efectivoEsperado, decimal efectivoContado)
        {
            return efectivoContado - efectivoEsperado;
        }

        private static void Validar_Usuario(ENTIDAD_USUARIO usuario)
        {
            if (!Puede_Operar(usuario))
                throw new InvalidOperationException(
                    "El usuario no tiene permisos para operar la caja " +
                    "o no tiene una sede asignada.");
        }

        private static void Validar_Monto(
            decimal monto, string nombre)
        {
            if (monto < 0)
                throw new InvalidOperationException(
                    "El " + nombre + " no puede ser negativo.");

            if (monto > MONTO_MAXIMO)
                throw new InvalidOperationException(
                    "El " + nombre + " supera el limite permitido.");

            if (decimal.Round(monto, 2) != monto)
                throw new InvalidOperationException(
                    "El " + nombre +
                    " debe tener como maximo dos decimales.");
        }

        private static string Validar_Observacion(string observacion)
        {
            observacion = (observacion ?? "").Trim();

            if (observacion.Length > 250)
                throw new InvalidOperationException(
                    "La observacion no puede superar los 250 caracteres.");

            return observacion.Length == 0 ? null : observacion;
        }
    }
}
