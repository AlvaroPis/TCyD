using System;
using System.Collections.Generic;
using System.Linq;

namespace Trabajo_de_Campo_y_Diploma.Controladora.Produccion
{
    // ================= Patrón State =================
    // El estado de una Orden de Fabricación (Pendiente / Completado / Suspendido)
    // encapsula las reglas de transición: desde cada estado solo se puede pasar a
    // ciertos estados, y algunos estados permiten o no eliminar la orden.

    // --- Estado (clase base) ---
    public abstract class EstadoOrden
    {
        public abstract string Nombre { get; }

        // Estados a los que se puede transicionar desde éste.
        public abstract List<string> TransicionesPermitidas();

        // Regla por estado: si la orden puede eliminarse.
        public virtual bool PuedeEliminar() { return true; }

        public bool PuedeTransicionarA(string destino)
        {
            return TransicionesPermitidas().Contains(destino);
        }

        // Fábrica: crea el estado concreto a partir del nombre guardado.
        public static EstadoOrden Crear(string nombre)
        {
            switch (nombre)
            {
                case "Completado": return new EstadoCompletado();
                case "Suspendido": return new EstadoSuspendido();
                default: return new EstadoPendiente();
            }
        }
    }

    // --- Estados concretos ---
    public class EstadoPendiente : EstadoOrden
    {
        public override string Nombre { get { return "Pendiente"; } }
        public override List<string> TransicionesPermitidas()
        {
            // Una orden pendiente puede completarse o suspenderse.
            return new List<string> { "Completado", "Suspendido" };
        }
    }

    public class EstadoSuspendido : EstadoOrden
    {
        public override string Nombre { get { return "Suspendido"; } }
        public override List<string> TransicionesPermitidas()
        {
            // Una orden suspendida primero debe reactivarse (volver a Pendiente).
            return new List<string> { "Pendiente" };
        }
    }

    public class EstadoCompletado : EstadoOrden
    {
        public override string Nombre { get { return "Completado"; } }
        public override List<string> TransicionesPermitidas()
        {
            // Estado terminal: no admite más cambios.
            return new List<string>();
        }
        public override bool PuedeEliminar() { return false; }
    }

    // --- Contexto: mantiene el estado actual y delega en él ---
    public class ContextoEstadoOrden
    {
        public EstadoOrden Estado { get; private set; }

        public ContextoEstadoOrden(string estadoActual)
        {
            Estado = EstadoOrden.Crear(estadoActual);
        }

        public List<string> Transiciones() { return Estado.TransicionesPermitidas(); }
        public bool PuedeEliminar() { return Estado.PuedeEliminar(); }
        public bool PuedeIrA(string destino) { return Estado.PuedeTransicionarA(destino); }

        // Aplica una transición si es válida; si no, lanza una excepción con el motivo.
        public void CambiarA(string destino)
        {
            if (!Estado.PuedeTransicionarA(destino))
                throw new InvalidOperationException(
                    "No se puede pasar de '" + Estado.Nombre + "' a '" + destino + "'.");
            Estado = EstadoOrden.Crear(destino);
        }
    }
}
