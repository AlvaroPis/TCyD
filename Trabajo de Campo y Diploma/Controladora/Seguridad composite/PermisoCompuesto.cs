using System.Collections.Generic;
using System.Linq;

namespace Trabajo_de_Campo_y_Diploma.Controladora.Seguridad_composite
{
    // Nodo compuesto del Composite: agrupa otros componentes (módulos, formularios,
    // permisos) y delega la verificación recursivamente en sus hijos.
    public class PermisoCompuesto : PermisoComponent
    {
        private readonly string _nombre;
        private readonly List<PermisoComponent> _hijos = new List<PermisoComponent>();

        public PermisoCompuesto(string nombre)
        {
            _nombre = nombre;
        }

        public string Nombre { get { return _nombre; } }

        public override void Add(PermisoComponent component)
        {
            _hijos.Add(component);
        }

        public override void Remove(PermisoComponent component)
        {
            _hijos.Remove(component);
        }

        // Tiene el permiso si ALGUNO de sus hijos lo tiene (recursivo).
        public override bool valiPermiso(string permissionName)
        {
            return _hijos.Any(hijo => hijo.valiPermiso(permissionName));
        }
    }
}
