using System;
using System.Collections.Generic;
using System.Linq;
using Trabajo_de_Campo_y_Diploma.Modelo;

namespace Trabajo_de_Campo_y_Diploma.Controladora.Seguridad_composite
{
    public class PermisoGrupo : PermisoComponent
    {
        private static PermisoGrupo instancia;

        public static PermisoGrupo Obtener_instancia()
        {
            if (instancia == null)
            {
                instancia = new PermisoGrupo();
            }
            return instancia;
        }
        private PermisoGrupo() { }

        private readonly List<PermisoComponent> _components = new List<PermisoComponent>();
        private List<Permisos> todosLosPermisos;

        public override void Add(PermisoComponent component)
        {
            _components.Add(component);
        }

        public override void Remove(PermisoComponent component)
        {
            _components.Remove(component);
        }

        // Composite: la verificación se delega recursivamente en los hijos
        // (módulos → formularios → permisos simples). Devuelve true si alguna
        // hoja del árbol coincide con el permiso buscado.
        public override bool valiPermiso(string permissionName)
        {
            return _components.Any(componente => componente.valiPermiso(permissionName));
        }

        // Olvida los permisos cargados: se usa al cerrar la sesión, para que
        // nadie opere con los permisos del usuario anterior.
        public void Limpiar()
        {
            _components.Clear();
            todosLosPermisos = null;
        }

        // Arma el árbol Composite con los permisos efectivos del usuario:
        // raíz (este PermisoGrupo) → PermisoCompuesto(módulo) → PermisoCompuesto(formulario) → PermisoSimple(permiso).
        private void ConstruirArbol(List<Permisos> permisosEfectivos)
        {
            _components.Clear();
            if (permisosEfectivos == null || permisosEfectivos.Count == 0)
                return;

            using (var context = new Contexto())
            {
                var formularios = context.Formularios.ToList();
                var modulos = context.Modulos.ToList();

                var porModulo = permisosEfectivos.GroupBy(p =>
                    formularios.Where(f => f.id_formulario == p.id_formulario)
                               .Select(f => (int?)f.id_modulo).FirstOrDefault());

                foreach (var grupoModulo in porModulo)
                {
                    var modulo = modulos.FirstOrDefault(m => m.id_modulo == grupoModulo.Key);
                    var moduloNodo = new PermisoCompuesto(modulo != null ? modulo.nombre : "Módulo");

                    foreach (var grupoForm in grupoModulo.GroupBy(p => p.id_formulario))
                    {
                        var form = formularios.FirstOrDefault(f => f.id_formulario == grupoForm.Key);
                        var formNodo = new PermisoCompuesto(form != null ? form.nombre : "Formulario");

                        foreach (var permiso in grupoForm)
                            formNodo.Add(new PermisoSimple(permiso.nombre_permiso));

                        moduloNodo.Add(formNodo);
                    }

                    Add(moduloNodo); // agrega el módulo a la raíz
                }
            }
        }

        public List<Permisos> GetPermisosUsuario(int idUsuario)
        {
            Console.WriteLine($"   GetPermisosUsuario para ID: {idUsuario}");

            try
            {
                var context = new Contexto();

                context.Database.Connection.Open();

                var permisosUsuario = context.Permisos
                    .Where(p => p.estado != false) // habilitado = true o sin definir, igual que en la grilla de admin
                    .Where(p => p.Usuarios.Any(u => u.id_usuario == idUsuario))
                    .ToList();

                context.Database.Connection.Close();

                Console.WriteLine($"     Encontrados: {permisosUsuario.Count}");
                return permisosUsuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"     ERROR: {ex.Message}");
                return new List<Permisos>();
            }
        }

        public List<Permisos> GetPermisosGrupo(int idUsuario)
        {
            Console.WriteLine($"   GetPermisosGrupo para ID: {idUsuario}");

            try
            {
                var context = new Contexto();
                context.Database.Connection.Open();

                var gruposUsuario = context.Grupos
                    .Where(g => g.estado == true)
                    .Where(g => g.Usuarios.Any(u => u.id_usuario == idUsuario))
                    .ToList();

                Console.WriteLine($"     Grupos del usuario: {gruposUsuario.Count}");

                var permisosGrupos = new List<Permisos>();
                foreach (var grupo in gruposUsuario)
                {
                    var permisosDelGrupo = context.Permisos
                        .Where(p => p.estado != false) // habilitado = true o sin definir, igual que en la grilla de admin
                        .Where(p => p.Grupos.Any(g => g.id_grupo == grupo.id_grupo))
                        .ToList();

                    permisosGrupos.AddRange(permisosDelGrupo);
                    Console.WriteLine($"     Grupo '{grupo.grupo_nombre}': {permisosDelGrupo.Count} permisos");
                }

                context.Database.Connection.Close();

                return permisosGrupos.Distinct().ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"     ERROR: {ex.Message}");
                return new List<Permisos>();
            }
        }

        public List<Permisos> GetPermisosLogin(int idUsuario)
        {
            Console.WriteLine($"\n=== GET PERMISOS LOGIN (Usuario: {idUsuario}) ===");

            try
            {
                var permisosUsuario = GetPermisosUsuario(idUsuario);
                var permisosGrupos = GetPermisosGrupo(idUsuario);

                todosLosPermisos = permisosUsuario
                    .Union(permisosGrupos)
                    .Distinct()
                    .ToList();

                // Quitar los permisos denegados explícitamente a este usuario
                // (excepciones que anulan lo heredado del grupo).
                var denegados = new HashSet<int>(GetPermisoIdsDenegados(idUsuario));
                if (denegados.Count > 0)
                    todosLosPermisos = todosLosPermisos
                        .Where(p => !denegados.Contains(p.id_permiso))
                        .ToList();

                // Construye el árbol Composite con los permisos efectivos.
                ConstruirArbol(todosLosPermisos);

                Console.WriteLine($"Permisos directos: {permisosUsuario.Count}");
                Console.WriteLine($"Permisos por grupos: {permisosGrupos.Count}");
                Console.WriteLine($"Total único: {todosLosPermisos.Count}");

                if (todosLosPermisos.Count > 0)
                {
                    Console.WriteLine("Lista de permisos:");
                    foreach (var permiso in todosLosPermisos)
                    {
                        Console.WriteLine($"  - {permiso.nombre_permiso}");
                    }
                }
                else
                {
                    Console.WriteLine("⚠ No se encontraron permisos");
                }

                return todosLosPermisos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR GetPermisosLogin: {ex.Message}");
                return new List<Permisos>();
            }
        }

        // Ids de permisos denegados explícitamente a un usuario.
        public List<int> GetPermisoIdsDenegados(int idUsuario)
        {
            using (var context = new Contexto())
            {
                return context.Database.SqlQuery<int>(
                    "SELECT Permisos_id_permiso FROM UsuariosPermisosDenegados WHERE Usuario_id_usuario = @p0",
                    idUsuario).ToList();
            }
        }

        public List<Formularios> GetFormulariosUsuario(int idUsuario)
        {
            Console.WriteLine($"\n=== GET FORMULARIOS USUARIO (ID: {idUsuario}) ===");

            try
            {
                var context = new Contexto();
                context.Database.Connection.Open();

                var todosFormularios = context.Formularios.ToList();
                Console.WriteLine($"Formularios en BD: {todosFormularios.Count}");
                foreach (var f in todosFormularios)
                {
                    Console.WriteLine($"  - {f.nombre} (ID: {f.id_formulario})");
                }

                var permisos = GetPermisosLogin(idUsuario);

                var formulariosUsuario = permisos
                    .Where(p => p.Formularios != null && p.estado != false)
                    .Select(p => p.Formularios)
                    .Distinct()
                    .ToList();

                context.Database.Connection.Close();

                Console.WriteLine($"Formularios del usuario: {formulariosUsuario.Count}");

                return formulariosUsuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR GetFormulariosUsuario: {ex.Message}");

                // ponytail: fail-closed, sin permisos válidos no se otorga acceso por defecto
                return new List<Formularios>();
            }
        }

        public List<Modulos> GetModulosUsuario(int idUsuario)
        {
            Console.WriteLine($"\n=== GET MÓDULOS USUARIO (ID: {idUsuario}) ===");

            try
            {
                var formularios = GetFormulariosUsuario(idUsuario);

                var modulos = formularios
                    .Where(f => f.Modulos != null)
                    .Select(f => f.Modulos)
                    .Distinct()
                    .ToList();

                Console.WriteLine($"Módulos encontrados: {modulos.Count}");

                return modulos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR GetModulosUsuario: {ex.Message}");
                // ponytail: fail-closed, sin permisos válidos no se otorga acceso por defecto
                return new List<Modulos>();
            }
        }
    }
}