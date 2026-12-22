using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabajo_de_Campo_y_Diploma.Modelo
{
    public partial class Orden_de_Fabricaciones
    {
        public Orden_de_Fabricaciones()
        {
            Linea_Orden_de_Fabricaciones = new HashSet<Linea_Orden_de_Fabricaciones>();
        }

        [Key]
        public int OrdenFabricacionId { get; set; }

        public DateTime Fecha { get; set; }

        public int UsuarioId { get; set; }

        public int ClienteId { get; set; }

        public string descripcion { get; set; }

        // Completado / Pendiente / Suspendido
        public string estado { get; set; }

        [ForeignKey("UsuarioId")]
        public virtual Usuarios Usuario { get; set; }

        [ForeignKey("ClienteId")]
        public virtual Clientes Cliente { get; set; }

        public virtual ICollection<Linea_Orden_de_Fabricaciones> Linea_Orden_de_Fabricaciones { get; set; }
    }
}
