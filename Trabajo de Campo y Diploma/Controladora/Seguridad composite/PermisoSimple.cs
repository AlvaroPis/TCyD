using System;

namespace Trabajo_de_Campo_y_Diploma.Controladora.Seguridad_composite
{
    // Hoja del Composite: representa un permiso concreto.
    public class PermisoSimple : PermisoComponent
    {
        private readonly string _nombrePermiso;

        public PermisoSimple(string nombrePermiso)
        {
            _nombrePermiso = nombrePermiso;
        }

        // Una hoja no tiene hijos.
        public override void Add(PermisoComponent component)
        {
            throw new NotSupportedException("Un permiso simple (hoja) no admite hijos.");
        }

        public override void Remove(PermisoComponent component)
        {
            throw new NotSupportedException("Un permiso simple (hoja) no admite hijos.");
        }

        // Tiene el permiso si su nombre coincide.
        public override bool valiPermiso(string permissionName)
        {
            return string.Equals(_nombrePermiso, permissionName, StringComparison.Ordinal);
        }
    }
}
