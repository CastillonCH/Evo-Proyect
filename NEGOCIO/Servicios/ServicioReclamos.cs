using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ENTIDADES;

namespace NEGOCIO
{
    // Reclamo: disconformidad con el producto o servicio.  Queja: malestar con la atención.
    public static class TiposReclamo
    {
        public const string RECLAMO = "Reclamo";
        public const string QUEJA = "Queja";
    }

    public static class EstadosReclamo
    {
        public const string PENDIENTE = "Pendiente";
        public const string ATENDIDO = "Atendido";
    }

    // SOLID: SRP – Reglas del Libro de Reclamaciones: qué datos son obligatorios,
    // quién puede responder y el plazo de respuesta.
    // SOLID: DIP – Recibe IReclamoRepositorio por constructor.
    public class ServicioReclamos
    {
        // Plazo para responder al consumidor (días hábiles)
        public const int PLAZO_DIAS_HABILES = 15;
        private const string ADMINISTRADOR = "Administrador";

        private readonly IReclamoRepositorio _repositorio;

        public ServicioReclamos(IReclamoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public DataTable Cargar_Sedes() { return _repositorio.Cargar_Sedes(); }

        public ENTIDAD_VENTA_RECLAMO Buscar_Venta(string codigo)
        {
            codigo = (codigo ?? "").Trim().ToUpper();
            if (codigo == "")
                throw new InvalidOperationException("Ingrese el número de venta o de pedido que figura en el comprobante.");

            ENTIDAD_VENTA_RECLAMO venta = _repositorio.Buscar_Venta(codigo);
            if (venta == null)
                throw new InvalidOperationException("No existe una venta con el código " + codigo + ".");
            return venta;
        }

        public string Registrar(ENTIDAD_RECLAMO reclamo)
        {
            if (string.IsNullOrEmpty(reclamo.ID_Venta))
                throw new InvalidOperationException("Busque primero la venta del comprobante.");
            if (reclamo.Tipo != TiposReclamo.RECLAMO && reclamo.Tipo != TiposReclamo.QUEJA)
                throw new InvalidOperationException("Indique si es un reclamo o una queja.");
            if (Texto(reclamo.Nom_Consumidor).Length < 3)
                throw new InvalidOperationException("Ingrese el nombre del consumidor.");
            if (!Documento_Valido(Texto(reclamo.Doc_Consumidor)))
                throw new InvalidOperationException("El documento debe ser un DNI de 8 dígitos o un carné de extranjería de 9 a 12 caracteres.");
            if (Texto(reclamo.Contacto_Consumidor).Length < 6)
                throw new InvalidOperationException("Ingrese un teléfono o correo para enviar la respuesta.");
            if (Texto(reclamo.Detalle).Length < 15)
                throw new InvalidOperationException("Describa lo ocurrido con más detalle (mínimo 15 caracteres).");
            if (Texto(reclamo.Pedido_Consumidor).Length < 5)
                throw new InvalidOperationException("Indique qué solicita el consumidor.");

            // Una queja es sobre la atención, no sobre un producto
            if (reclamo.Tipo == TiposReclamo.QUEJA)
                reclamo.ID_Detalle_Venta = null;

            reclamo.Nom_Consumidor = Texto(reclamo.Nom_Consumidor);
            reclamo.Doc_Consumidor = Texto(reclamo.Doc_Consumidor).ToUpper();
            reclamo.Contacto_Consumidor = Texto(reclamo.Contacto_Consumidor);
            reclamo.Detalle = Texto(reclamo.Detalle);
            reclamo.Pedido_Consumidor = Texto(reclamo.Pedido_Consumidor);
            reclamo.Estado = EstadosReclamo.PENDIENTE;
            reclamo.Fec_Registro = DateTime.Now;

            return _repositorio.Registrar(reclamo);
        }

        // Carga la bandeja y calcula los días hábiles transcurridos y si ya venció el plazo
        public List<ENTIDAD_RECLAMO> Cargar_Reclamos(string idSede, string estado)
        {
            List<ENTIDAD_RECLAMO> reclamos = _repositorio.Cargar_Reclamos(idSede, estado);
            foreach (ENTIDAD_RECLAMO reclamo in reclamos)
            {
                reclamo.Dias_Habiles = Contar_Dias_Habiles(reclamo.Fec_Registro, reclamo.Fec_Respuesta ?? DateTime.Now);
                reclamo.Vencido = reclamo.Estado == EstadosReclamo.PENDIENTE && reclamo.Dias_Habiles > PLAZO_DIAS_HABILES;
            }
            return reclamos;
        }

        public void Responder(ENTIDAD_RECLAMO reclamo, string respuesta, ENTIDAD_USUARIO usuario)
        {
            if (usuario == null || usuario.Perfil != ADMINISTRADOR)
                throw new InvalidOperationException("Solo el administrador puede responder reclamos.");
            if (reclamo == null)
                throw new InvalidOperationException("Seleccione un reclamo de la lista.");
            if (reclamo.Estado == EstadosReclamo.ATENDIDO)
                throw new InvalidOperationException("Este reclamo ya fue atendido.");
            if (Texto(respuesta).Length < 15)
                throw new InvalidOperationException("Escriba la respuesta al consumidor (mínimo 15 caracteres).");

            if (!_repositorio.Responder(reclamo.ID_Reclamo, Texto(respuesta)))
                throw new InvalidOperationException("El reclamo ya había sido atendido por otro usuario.");
        }

        // Días de lunes a viernes desde el día siguiente al registro hasta la fecha indicada
        // (no descuenta feriados)
        public static int Contar_Dias_Habiles(DateTime desde, DateTime hasta)
        {
            int dias = 0;
            for (DateTime dia = desde.Date.AddDays(1); dia <= hasta.Date; dia = dia.AddDays(1))
            {
                if (dia.DayOfWeek != DayOfWeek.Saturday && dia.DayOfWeek != DayOfWeek.Sunday)
                    dias++;
            }
            return dias;
        }

        // DNI: 8 dígitos.  Carné de extranjería o pasaporte: 9 a 12 letras o dígitos
        private static bool Documento_Valido(string documento)
        {
            if (documento.All(char.IsDigit) && documento.Length == 8)
                return true;
            return documento.Length >= 9 && documento.Length <= 12 && documento.All(char.IsLetterOrDigit);
        }

        private static string Texto(string valor)
        {
            return (valor ?? "").Trim();
        }
    }
}
