using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Trabajo_de_Campo_y_Diploma.Modelo;

namespace Trabajo_de_Campo_y_Diploma.Controladora
{
    public class Cliente
    {
        private static Cliente cliente;

        public static Cliente Obtener_instancia()
        {
            if (cliente == null)
            {
                cliente = new Cliente();
            }
            return cliente;
        }

        private Cliente() { }

        public List<Trabajo_de_Campo_y_Diploma.Modelo.Clientes> GetCliente(int dni)
        {
            var clientesConDni = from cliente in Trabajo_de_Campo_y_Diploma.Modelo.Contexto.Obtener_instancia().Clientes.AsNoTracking()
                                 where cliente.dni == dni
                                 select cliente;
            return clientesConDni.ToList();
        }

        public List<Trabajo_de_Campo_y_Diploma.Modelo.Clientes> GetClienteID(int id_cliente)
        {
            var clientes = from cliente in Trabajo_de_Campo_y_Diploma.Modelo.Contexto.Obtener_instancia().Clientes.AsNoTracking()
                           where cliente.id_cliente == id_cliente
                           select cliente;
            return clientes.ToList();
        }

        public System.Collections.IList getClientes()
        {
            var clientesConDni = from cliente in Trabajo_de_Campo_y_Diploma.Modelo.Contexto.Obtener_instancia().Clientes.AsNoTracking()
                                 select cliente;
            return clientesConDni.ToList();
        }

        // Cada guardado usa su propio contexto: si falla, el dato inválido no queda
        // pendiente en el contexto compartido bloqueando los guardados siguientes.
        public void agregarCliente(Trabajo_de_Campo_y_Diploma.Modelo.Clientes cliente)
        {
            using (var ctx = new Contexto())
            {
                ctx.Clientes.Add(cliente);
                ctx.SaveChanges();
            }
        }

        public void modificarCliente(Trabajo_de_Campo_y_Diploma.Modelo.Clientes cliente)
        {
            using (var ctx = new Contexto())
            {
                var existente = ctx.Clientes.Find(cliente.id_cliente);
                if (existente == null) return;
                ctx.Entry(existente).CurrentValues.SetValues(cliente);
                ctx.SaveChanges();
            }
        }

        // Baja lógica: el cliente queda inactivo y conserva sus datos.
        public void eliminarCliente(Trabajo_de_Campo_y_Diploma.Modelo.Clientes cliente)
        {
            cliente.estado = false;
            modificarCliente(cliente);
        }

    }
}