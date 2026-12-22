using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Trabajo_de_Campo_y_Diploma.Modelo;

namespace Trabajo_de_Campo_y_Diploma.Controladora
{
    public class OrdenFabricacion
    {
        private static OrdenFabricacion instancia;

        public static OrdenFabricacion Obtener_instancia()
        {
            if (instancia == null)
                instancia = new OrdenFabricacion();
            return instancia;
        }
        private OrdenFabricacion() { }

        // Estados válidos de una orden de fabricación.
        public static readonly string[] Estados = { "Pendiente", "Completado", "Suspendido" };

        // Lista todas las órdenes con su usuario y cliente.
        public List<Orden_de_Fabricaciones> ObtenerOrdenes()
        {
            using (var ctx = new Contexto())
            {
                return ctx.Orden_de_Fabricaciones
                    .Include(o => o.Usuario)
                    .Include(o => o.Cliente)
                    .OrderByDescending(o => o.OrdenFabricacionId)
                    .ToList();
            }
        }

        // Una orden con sus líneas (y los productos de cada línea).
        public Orden_de_Fabricaciones ObtenerOrdenConLineas(int id)
        {
            using (var ctx = new Contexto())
            {
                return ctx.Orden_de_Fabricaciones
                    .Include(o => o.Usuario)
                    .Include(o => o.Cliente)
                    .Include(o => o.Linea_Orden_de_Fabricaciones.Select(l => l.Producto))
                    .FirstOrDefault(o => o.OrdenFabricacionId == id);
            }
        }

        // Guarda una orden nueva junto con sus líneas. Toda orden nace Pendiente:
        // después cambia de estado según las reglas del patrón State.
        public int GuardarOrden(Orden_de_Fabricaciones orden)
        {
            orden.estado = new Produccion.EstadoPendiente().Nombre;
            using (var ctx = Auditoria.Obtener_instancia().CrearContextoAuditado())
            {
                ctx.Orden_de_Fabricaciones.Add(orden);
                ctx.SaveChanges();
                return orden.OrdenFabricacionId;
            }
        }

        // Cambia solo el estado de una orden. Lanza una excepción si el estado
        // guardado no permite pasar al nuevo.
        public void CambiarEstado(int id, string estado)
        {
            using (var ctx = Auditoria.Obtener_instancia().CrearContextoAuditado())
            {
                var orden = ctx.Orden_de_Fabricaciones.Find(id);
                if (orden == null) return;
                new Produccion.ContextoEstadoOrden(orden.estado).CambiarA(estado);
                orden.estado = estado;
                ctx.SaveChanges();
            }
        }

        // Elimina una orden y sus líneas.
        public void EliminarOrden(int id)
        {
            using (var ctx = Auditoria.Obtener_instancia().CrearContextoAuditado())
            {
                using (var tx = ctx.Database.BeginTransaction())
                {
                    try
                    {
                        var orden = ctx.Orden_de_Fabricaciones.Find(id);
                        if (orden != null && !new Produccion.ContextoEstadoOrden(orden.estado).PuedeEliminar())
                            throw new Exception("Una orden en estado '" + orden.estado + "' no se puede eliminar.");

                        var lineas = ctx.Linea_Orden_de_Fabricaciones
                            .Where(l => l.OrdenFabricacionId == id).ToList();
                        ctx.Linea_Orden_de_Fabricaciones.RemoveRange(lineas);

                        if (orden != null)
                            ctx.Orden_de_Fabricaciones.Remove(orden);

                        ctx.SaveChanges();
                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        throw new Exception("Error al eliminar la orden. " + ex.Message);
                    }
                }
            }
        }
    }
}
