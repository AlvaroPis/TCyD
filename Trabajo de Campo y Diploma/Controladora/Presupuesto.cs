using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trabajo_de_Campo_y_Diploma.Modelo;
using System.Data.Entity;

namespace Trabajo_de_Campo_y_Diploma.Controladora
{
    public class Presupuesto
    {
        private static Presupuesto instancia;

        public static Presupuesto Obtener_instancia()
        {
            if (instancia == null)
                instancia = new Presupuesto();
            return instancia;
        }

        public int GuardarPresupuesto(Presupuestos presupuesto)
        {
            using (var context = new Contexto())
            {
                using (var dbContextTransaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        if (presupuesto.Linea_Presupuestos.Count == 0)
                            throw new Exception("El presupuesto debe tener al menos un producto.");

                        // 1. Validar stock primero
                        foreach (var item in presupuesto.Linea_Presupuestos)
                        {
                            var producto = context.Productos.Find(item.ProductoId);
                            if (producto == null)
                                throw new Exception($"Producto con ID {item.ProductoId} no encontrado");

                            // Suma todas las líneas del mismo producto, por si está repetido.
                            var requerido = presupuesto.Linea_Presupuestos
                                .Where(l => l.ProductoId == item.ProductoId).Sum(l => l.Cantidad);
                            if ((producto.stock ?? 0) < requerido)
                                throw new Exception($"Stock insuficiente para {producto.descripcion}. Disponible: {producto.stock ?? 0}, Requerido: {requerido}");
                        }

                        // 2. Actualizar stocks
                        foreach (var item in presupuesto.Linea_Presupuestos)
                        {
                            var producto = context.Productos.Find(item.ProductoId);
                            producto.stock -= (int)item.Cantidad;
                            context.Entry(producto).State = EntityState.Modified;
                        }

                        // 3. Guardar el presupuesto junto con sus líneas.
                        // EF inserta las Linea_Presupuestos en cascada a partir de la
                        // colección del presupuesto, por lo que NO se deben agregar de nuevo
                        // (hacerlo duplicaba las líneas en la base).
                        context.Presupuestos.Add(presupuesto);
                        context.SaveChanges();

                        dbContextTransaction.Commit();

                        return presupuesto.PresupuestoId;
                    }
                    catch (Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        // Loggear el error (puedes usar tu sistema de logging)
                        throw new Exception("Error al guardar presupuesto. Cambios revertidos. " + ex.Message);
                    }
                }
            }
        }

        // Función para obtener productos disponibles con stock
        public List<Productos> ObtenerProductosDisponibles()
        {
            using (var context = new Contexto())
            {
                try
                {
                    return context.Productos
                        .Where(p => p.stock > 0)        // Solo productos con stock
                        .OrderBy(p => p.descripcion)    // Ordenados alfabéticamente
                        .ToList();
                }
                catch (Exception ex)
                {
                    // Puedes loggear el error aquí
                    throw new Exception("Error al obtener productos: " + ex.Message);
                }
            }
        }

        // Lista todos los presupuestos guardados (con su cliente).
        public List<Presupuestos> ObtenerPresupuestos()
        {
            using (var context = new Contexto())
            {
                return context.Presupuestos
                    .Include(p => p.Cliente)
                    .OrderByDescending(p => p.PresupuestoId)
                    .ToList();
            }
        }

        // Obtiene un presupuesto con sus líneas y los productos de cada línea.
        public Presupuestos ObtenerPresupuestoConLineas(int presupuestoId)
        {
            using (var context = new Contexto())
            {
                return context.Presupuestos
                    .Include(p => p.Cliente)
                    .Include(p => p.Linea_Presupuestos.Select(l => l.Producto))
                    .FirstOrDefault(p => p.PresupuestoId == presupuestoId);
            }
        }

        // Elimina un presupuesto y sus líneas, y devuelve al stock lo que descontó.
        public void EliminarPresupuesto(int presupuestoId)
        {
            using (var context = new Contexto())
            {
                using (var tx = context.Database.BeginTransaction())
                {
                    try
                    {
                        var lineas = context.Linea_Presupuestos
                            .Where(l => l.PresupuestoId == presupuestoId)
                            .ToList();
                        foreach (var linea in lineas)
                        {
                            var producto = context.Productos.Find(linea.ProductoId);
                            if (producto != null)
                                producto.stock = (producto.stock ?? 0) + (int)linea.Cantidad;
                        }
                        context.Linea_Presupuestos.RemoveRange(lineas);

                        var presupuesto = context.Presupuestos.Find(presupuestoId);
                        if (presupuesto != null)
                            context.Presupuestos.Remove(presupuesto);

                        context.SaveChanges();
                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        throw new Exception("Error al eliminar el presupuesto. " + ex.Message);
                    }
                }
            }
        }

        // Función para obtener todos los productos (para armar el presupuesto)
        public List<Productos> ObtenerTodosLosProductos()
        {
            using (var context = new Contexto())
            {
                return context.Productos
                    .OrderBy(p => p.descripcion)
                    .ToList();
            }
        }

        // Función para obtener un producto específico por ID
        public Productos ObtenerProductoPorId(int productoId)
        {
            using (var context = new Contexto())
            {
                return context.Productos
                    .FirstOrDefault(p => p.ProductoId == productoId);
            }
        }

        // Resto de tus métodos (GuardarPresupuesto, etc.)
    }
}
