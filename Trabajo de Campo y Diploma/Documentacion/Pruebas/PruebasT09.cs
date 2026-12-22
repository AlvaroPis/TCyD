// Pruebas del punto T09. Se ejecutan sobre una COPIA de la base (MiBaseDeDatos_PruebaT09).
// Caja blanca: Presupuesto.GuardarPresupuesto (ruta basica).
// Caja negra: alta de clientes desde modal_clientes (particion equivalente y valores limite).
using System; using System.Collections.Generic; using System.Linq; using System.Reflection; using System.Runtime.InteropServices; using System.Text; using System.Threading; using System.Windows.Forms;
using Trabajo_de_Campo_y_Diploma.Modelo; using C = Trabajo_de_Campo_y_Diploma.Controladora;
static class PruebasT09
{
    static int fallas = 0;
    static void Caso(string id, string entrada, string esperado, string obtenido)
    {
        bool ok = esperado == obtenido; if (!ok) fallas++;
        Console.Error.WriteLine(id + " | " + entrada + " | " + esperado + " | " + obtenido + " | " + (ok ? "PASA" : "FALLA"));
    }

    // ---------- Caja blanca ----------
    static int Stock(int id) { using (var c = new Contexto()) return Convert.ToInt32(c.Productos.Find(id).stock); }
    static int Cuantos() { using (var c = new Contexto()) return c.Presupuestos.Count(); }
    static void Guardar(string id, string entrada, string esperado, params int[] prodCant)
    {
        int s1 = Stock(1), n = Cuantos(); string r;
        var p = new Presupuestos { Fecha = DateTime.Now, ClienteId = 1, UsuarioId = 1, Total = 1 };
        for (int i = 0; i < prodCant.Length; i += 2)
            p.Linea_Presupuestos.Add(new Linea_Presupuestos { ProductoId = prodCant[i], Cantidad = prodCant[i + 1], PrecioUnitario = 1, PrecioTotal = 1 });
        try { C.Presupuesto.Obtener_instancia().GuardarPresupuesto(p); r = "Guarda"; }
        catch (Exception ex)
        {
            r = ex.Message.Contains("no encontrado") ? "Error: producto no encontrado"
              : ex.Message.Contains("Stock insuficiente") ? "Error: stock insuficiente"
              : ex.Message.Contains("al menos un producto") ? "Error: sin productos" : "Error inesperado: " + ex.Message;
        }
        r += "; presupuestos +" + (Cuantos() - n) + "; stock " + s1 + "->" + Stock(1);
        Caso(id, entrada, esperado, r);
    }

    // ---------- Caja negra: lee y cierra los mensajes que muestra la pantalla ----------
    delegate bool Enum(IntPtr h, IntPtr l);
    [DllImport("user32")] static extern bool EnumThreadWindows(uint t, Enum f, IntPtr l);
    [DllImport("user32")] static extern bool EnumChildWindows(IntPtr p, Enum f, IntPtr l);
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32")] static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
    [DllImport("kernel32")] static extern uint GetCurrentThreadId();
    static readonly List<string> mensajes = new List<string>();
    static void Vigilar(uint hilo)
    {
        new Thread(() => { while (true) { EnumThreadWindows(hilo, (h, l) => {
            var k = new StringBuilder(64); GetClassName(h, k, 64); if (k.ToString() != "#32770") return true;
            string txt = ""; EnumChildWindows(h, (c, z) => { var q = new StringBuilder(64); GetClassName(c, q, 64); if (q.ToString() == "Static") { var w = new StringBuilder(500); GetWindowText(c, w, 500); if (w.Length > 0) txt = w.ToString(); } return true; }, IntPtr.Zero);
            if (txt != "") { lock (mensajes) if (!mensajes.Contains(txt)) mensajes.Add(txt); PostMessage(h, 0x10, IntPtr.Zero, IntPtr.Zero); } return true; }, IntPtr.Zero); Thread.Sleep(30); } }) { IsBackground = true }.Start();
    }
    static object Campo(object o, string n) { return o.GetType().GetField(n, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(o); }
    static string R(int n, char c = 'a') { return new string(c, n); }
    static void Alta(string id, string entrada, string esperado, string dni, string nombre, string email, string tel)
    {
        Contexto.Reset(); lock (mensajes) mensajes.Clear(); string r;
        var tipo = typeof(C.Cliente).Assembly.GetType("Trabajo_de_Campo_y_Diploma.Vista.Clientes.modal_clientes");
        var f = (Form)tipo.GetMethod("Obtener_instancia").Invoke(null, new object[] { 0 });
        ((TextBox)Campo(f, "txtdni")).Text = dni; ((TextBox)Campo(f, "txtnombre")).Text = nombre;
        ((TextBox)Campo(f, "txtemail")).Text = email; ((TextBox)Campo(f, "txtTEL")).Text = tel;
        try { tipo.GetMethod("button1_Click", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(f, new object[] { null, EventArgs.Empty });
              lock (mensajes) r = mensajes.Count > 0 ? mensajes[0] : "sin mensaje"; }
        catch (Exception ex) { r = "Excepcion: " + ex.GetBaseException().GetType().Name; }
        f.Dispose(); Caso(id, entrada, esperado, r);
    }

    [STAThread]
    static int Main()
    {
        Console.SetOut(System.IO.TextWriter.Null);
        using (var c = new Contexto()) if (c.Database.SqlQuery<string>("select db_name()").First() != "MiBaseDeDatos_PruebaT09") return 99;
        int s = Stock(1);
        Guardar("CB1", "Sin productos", "Error: sin productos; presupuestos +0; stock " + s + "->" + s);
        Guardar("CB2", "Producto 9999, cantidad 1", "Error: producto no encontrado; presupuestos +0; stock " + s + "->" + s, 9999, 1);
        Guardar("CB3", "Producto 1, cantidad stock+1", "Error: stock insuficiente; presupuestos +0; stock " + s + "->" + s, 1, s + 1);
        Guardar("CB4", "Producto 1, cantidad 2", "Guarda; presupuestos +1; stock " + s + "->" + (s - 2), 1, 2); s -= 2;
        Guardar("CB5", "Producto 1 x1 y producto 9999 x1", "Error: producto no encontrado; presupuestos +0; stock " + s + "->" + s, 1, 1, 9999, 1);
        Guardar("CB6", "Producto 1 en dos lineas que juntas superan el stock", "Error: stock insuficiente; presupuestos +0; stock " + s + "->" + s, 1, s, 1, 1);

        Vigilar(GetCurrentThreadId());
        const string ok = "Cliente guardado con exito", vacio = "Complete todos los campos", eT = "Número de telefono ingresado incorrecto", eM = "Email ingresado incorrecto", eD = "DNI ingresado incorrecto";
        const string largo = "El nombre y el email admiten hasta 60 caracteres y el teléfono hasta 20";
        string m = "ana@mail.com";
        Alta("CN1", "Todos los datos validos", ok, "40111222", "Ana", m, "3415551234");
        Alta("CN2", "Nombre vacio", vacio, "40111223", "", m, "341");
        Alta("CN3", "Nombre con solo espacios", vacio, "40111224", "   ", m, "341");
        Alta("CN4", "Telefono con letras", eT, "40111225", "Ana", m, "341abc");
        Alta("CN5", "Email sin arroba", eM, "40111226", "Ana", "anamail.com", "341");
        Alta("CN6", "DNI con letras", eD, "4011122A", "Ana", m, "341");
        Alta("CN7", "DNI ya registrado", "Ya existe un cliente con ese dni en la base", "40111222", "Ana", m, "341");
        Alta("VL1", "DNI de 7 digitos", eD, "4011122", "Ana", m, "341");
        Alta("VL2", "DNI de 8 digitos", ok, "40111230", "Ana", m, "341");
        Alta("VL3", "DNI de 9 digitos", eD, "401112234", "Ana", m, "341");
        Alta("VL4", "Nombre de 1 caracter", ok, "40111231", "A", m, "341");
        Alta("VL5", "Nombre de 60 caracteres", ok, "40111232", R(60), m, "341");
        Alta("VL6", "Nombre de 61 caracteres", largo, "40111233", R(61), m, "341");
        Alta("VL7", "Telefono de 1 digito", ok, "40111238", "Ana", m, "3");
        Alta("VL8", "Telefono de 20 digitos", ok, "40111234", "Ana", m, R(20, '3'));
        Alta("VL9", "Telefono de 21 digitos", largo, "40111235", "Ana", m, R(21, '3'));
        Alta("VL10", "Email de 60 caracteres", ok, "40111236", "Ana", R(51) + "@mail.com", "341");
        Alta("VL11", "Email de 61 caracteres", largo, "40111237", "Ana", R(52) + "@mail.com", "341");
        Console.Error.WriteLine("Fallas: " + fallas); return fallas;
    }
}
