using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Trabajo_de_Campo_y_Diploma.Modelo;

namespace Trabajo_de_Campo_y_Diploma.Controladora
{
    // ===== Estructuras de resultado =====

    // Fila del reporte de producción (por producto).
    public class FilaProduccion
    {
        public string Producto { get; set; }
        public int Pendiente { get; set; }
        public int Completado { get; set; }
        public int Suspendido { get; set; }
        public int Total { get { return Pendiente + Completado + Suspendido; } }
    }

    public class ResultadoProduccion
    {
        public List<FilaProduccion> Filas { get; set; } = new List<FilaProduccion>();
        // Para el gráfico de pizza: estado -> unidades.
        public Dictionary<string, int> PorEstado { get; set; } = new Dictionary<string, int>();
    }

    // Fila del reporte de conversión (por cliente).
    public class FilaConversion
    {
        public string Cliente { get; set; }
        public int Presupuestos { get; set; }
        public decimal Monto { get; set; }
        public int Ordenes { get; set; }
        public double Conversion
        {
            get { return Presupuestos > 0 ? (double)Ordenes / Presupuestos : 0; }
        }
    }

    public class ResultadoConversion
    {
        public List<FilaConversion> Filas { get; set; } = new List<FilaConversion>();
        // Para el gráfico de pizza: cliente -> monto presupuestado.
        public Dictionary<string, decimal> MontoPorCliente { get; set; } = new Dictionary<string, decimal>();
    }

    public class Reporte
    {
        private static Reporte instancia;

        public static Reporte Obtener_instancia()
        {
            if (instancia == null)
                instancia = new Reporte();
            return instancia;
        }
        private Reporte() { }

        // ===== Reporte 1: carga de producción por estado y producto =====
        public ResultadoProduccion ReporteProduccion(DateTime desde, DateTime hasta)
        {
            var res = new ResultadoProduccion();
            DateTime d = desde.Date;
            DateTime h = hasta.Date.AddDays(1); // límite superior exclusivo

            using (var ctx = new Contexto())
            {
                var lineas = ctx.Linea_Orden_de_Fabricaciones
                    .Include(l => l.Producto)
                    .Include(l => l.OrdenFabricacion)
                    .Where(l => l.OrdenFabricacion.Fecha >= d && l.OrdenFabricacion.Fecha < h)
                    .ToList();

                var porProducto = lineas
                    .GroupBy(l => l.Producto != null ? l.Producto.descripcion : "(sin producto)")
                    .OrderBy(g => g.Key);

                foreach (var g in porProducto)
                {
                    var fila = new FilaProduccion { Producto = g.Key };
                    foreach (var l in g)
                    {
                        int cant = (int)l.Cantidad;
                        string estado = l.OrdenFabricacion != null ? l.OrdenFabricacion.estado : "";
                        if (estado == "Pendiente") fila.Pendiente += cant;
                        else if (estado == "Completado") fila.Completado += cant;
                        else if (estado == "Suspendido") fila.Suspendido += cant;
                    }
                    res.Filas.Add(fila);
                }

                // Totales por estado (para la pizza)
                res.PorEstado["Pendiente"] = res.Filas.Sum(f => f.Pendiente);
                res.PorEstado["Completado"] = res.Filas.Sum(f => f.Completado);
                res.PorEstado["Suspendido"] = res.Filas.Sum(f => f.Suspendido);
            }
            return res;
        }

        // ===== Reporte 2: conversión de presupuestos a fabricación por cliente =====
        public ResultadoConversion ReporteConversion(DateTime desde, DateTime hasta)
        {
            var res = new ResultadoConversion();
            DateTime d = desde.Date;
            DateTime h = hasta.Date.AddDays(1);

            using (var ctx = new Contexto())
            {
                // Presupuestos por cliente en el período
                var presupuestos = ctx.Presupuestos
                    .Include(p => p.Cliente)
                    .Where(p => p.Fecha >= d && p.Fecha < h)
                    .ToList();

                // Órdenes por cliente en el período
                var ordenes = ctx.Orden_de_Fabricaciones
                    .Where(o => o.Fecha >= d && o.Fecha < h)
                    .ToList();

                var ordenesPorCliente = ordenes
                    .GroupBy(o => o.ClienteId)
                    .ToDictionary(g => g.Key, g => g.Count());

                var presupuestosPorCliente = presupuestos
                    .GroupBy(p => p.ClienteId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                // Incluye también a los clientes con órdenes pero sin presupuestos.
                var ids = presupuestosPorCliente.Keys.Union(ordenesPorCliente.Keys).ToList();
                var nombres = ctx.Clientes
                    .Where(c => ids.Contains(c.id_cliente))
                    .ToDictionary(c => c.id_cliente, c => c.nombre);

                foreach (var id in ids)
                {
                    string nombre;
                    if (!nombres.TryGetValue(id, out nombre) || nombre == null) nombre = "(sin cliente)";
                    List<Presupuestos> suyos;
                    if (!presupuestosPorCliente.TryGetValue(id, out suyos)) suyos = new List<Presupuestos>();
                    int ords;
                    ordenesPorCliente.TryGetValue(id, out ords);

                    res.Filas.Add(new FilaConversion
                    {
                        Cliente = nombre,
                        Presupuestos = suyos.Count,
                        Monto = suyos.Sum(p => p.Total),
                        Ordenes = ords
                    });
                }
                res.Filas = res.Filas.OrderByDescending(f => f.Monto).ThenBy(f => f.Cliente).ToList();

                // Dos clientes con el mismo nombre se suman en el gráfico.
                foreach (var g in res.Filas.GroupBy(f => f.Cliente))
                    res.MontoPorCliente[g.Key] = g.Sum(f => f.Monto);
            }
            return res;
        }
    }
}
