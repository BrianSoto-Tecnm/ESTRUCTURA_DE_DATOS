class Program
{
    static int Clave(string linea)
    {
        return int.Parse(linea.Substring(0, linea.IndexOf(',')));
    }

    static List<string> Leer(string ruta)
    {
        List<string> datos = new List<string>();
        if (!File.Exists(ruta))
            return datos;

        string[] lineas = File.ReadAllLines(ruta);
        for (int i = 0; i < lineas.Length; i++)
            if (lineas[i].Trim() != "")
                datos.Add(lineas[i]);
        return datos;
    }

    static void Escribir(string ruta, List<string> datos)
    {
        File.WriteAllLines(ruta, datos);
    }

    static void CrearArchivo(string ruta, int cantidad)
    {
        string[] acciones = { "Acceso", "Consulta", "Descarga", "Inicio de sesion", "Cambio" };
        Random azar = new Random();
        List<string> datos = new List<string>();

        for (int i = 0; i < cantidad; i++)
        {
            DateTime fecha = new DateTime(2024, 1, 1).AddDays(azar.Next(0, 366));
            int clave = int.Parse(fecha.ToString("yyyyMMdd"));
            datos.Add(clave + "," + acciones[azar.Next(0, acciones.Length)] + " " + (i + 1));
        }

        Escribir(ruta, datos);
    }

    static void Mostrar(string ruta, string titulo, int maximo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        List<string> datos = Leer(ruta);
        for (int i = 0; i < datos.Count && i < maximo; i++)
            Console.WriteLine("  " + datos[i]);
        if (datos.Count > maximo)
            Console.WriteLine("  ... " + (datos.Count - maximo) + " registros mas");
    }

    static List<List<string>> DetectarCorridas(List<string> datos)
    {
        List<List<string>> corridas = new List<List<string>>();
        List<string> actual = new List<string>();

        for (int i = 0; i < datos.Count; i++)
        {
            if (actual.Count == 0 || Clave(actual[actual.Count - 1]) <= Clave(datos[i]))
            {
                actual.Add(datos[i]);
            }
            else
            {
                corridas.Add(actual);
                actual = new List<string>();
                actual.Add(datos[i]);
            }
        }

        if (actual.Count > 0)
            corridas.Add(actual);

        return corridas;
    }

    static void DistribuirCorridas(List<List<string>> corridas, string auxiliar1, string auxiliar2)
    {
        List<string> parte1 = new List<string>();
        List<string> parte2 = new List<string>();

        for (int i = 0; i < corridas.Count; i++)
        {
            List<string> destino = (i % 2 == 0) ? parte1 : parte2;
            destino.AddRange(corridas[i]);
        }

        Escribir(auxiliar1, parte1);
        Escribir(auxiliar2, parte2);
    }

    static List<string> FusionarCorridas(List<List<string>> corridas1, List<List<string>> corridas2)
    {
        List<string> resultado = new List<string>();
        int i = 0;
        int j = 0;

        while (i < corridas1.Count && j < corridas2.Count)
        {
            List<string> a = corridas1[i];
            List<string> b = corridas2[j];
            int ia = 0;
            int ib = 0;

            while (ia < a.Count && ib < b.Count)
            {
                if (Clave(a[ia]) <= Clave(b[ib]))
                {
                    resultado.Add(a[ia]);
                    ia++;
                }
                else
                {
                    resultado.Add(b[ib]);
                    ib++;
                }
            }
            while (ia < a.Count)
            {
                resultado.Add(a[ia]);
                ia++;
            }
            while (ib < b.Count)
            {
                resultado.Add(b[ib]);
                ib++;
            }

            i++;
            j++;
        }

        while (i < corridas1.Count)
        {
            resultado.AddRange(corridas1[i]);
            i++;
        }
        while (j < corridas2.Count)
        {
            resultado.AddRange(corridas2[j]);
            j++;
        }

        return resultado;
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 14. Ordenamiento de bitacora por fecha o numero (mezcla natural) ===");
        Console.WriteLine();

        string original = "bitacora.csv";
        string auxiliar1 = "auxiliar1.csv";
        string auxiliar2 = "auxiliar2.csv";

        int cantidad = LeerEntero("Cantidad de registros de la bitacora (2 a 5000): ", 2, 5000);
        CrearArchivo(original, cantidad);

        Mostrar(original, "BITACORA ANTES DE ORDENAR", 15);

        List<List<string>> iniciales = DetectarCorridas(Leer(original));
        Console.WriteLine();
        Console.WriteLine("Corridas detectadas al inicio: " + iniciales.Count);

        int corridas = iniciales.Count;
        int pasadas = 0;

        while (corridas > 1)
        {
            pasadas++;
            List<List<string>> actuales = DetectarCorridas(Leer(original));

            DistribuirCorridas(actuales, auxiliar1, auxiliar2);
            List<List<string>> lados1 = DetectarCorridas(Leer(auxiliar1));
            List<List<string>> lados2 = DetectarCorridas(Leer(auxiliar2));
            List<string> resultado = FusionarCorridas(lados1, lados2);
            Escribir(original, resultado);

            corridas = DetectarCorridas(resultado).Count;
            Console.WriteLine("Pasada " + pasadas + ": " + actuales.Count + " segmentos fusionados, quedan " + corridas + " corrida(s)");
        }

        Mostrar(original, "BITACORA DESPUES DE ORDENAR", 15);

        Console.WriteLine();
        Console.WriteLine("Corridas detectadas al inicio: " + iniciales.Count);
        Console.WriteLine("Pasadas realizadas: " + pasadas);
        Console.WriteLine("Archivos auxiliares: " + auxiliar1 + " y " + auxiliar2);
    }

    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int valor;
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out valor) && valor >= minimo && valor <= maximo)
                return valor;
            Console.WriteLine("Dato no valido, intente de nuevo.");
        }
    }
}
