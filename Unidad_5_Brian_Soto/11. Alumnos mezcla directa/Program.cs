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

    static void CrearArchivo(string ruta)
    {
        string[] nombres = { "Ana Lopez", "Luis Perez", "Maria Ruiz", "Carlos Sosa", "Sofia Diaz", "Jorge Mora", "Elena Vargas", "Pedro Castro", "Rosa Luna", "Hugo Soto" };
        Random azar = new Random();
        List<string> datos = new List<string>();

        for (int i = 0; i < nombres.Length; i++)
        {
            int matricula = azar.Next(100000, 999999);
            datos.Add(matricula + "," + nombres[i] + "," + azar.Next(60, 101));
        }

        Escribir(ruta, datos);
    }

    static void Mostrar(string ruta, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        List<string> datos = Leer(ruta);
        for (int i = 0; i < datos.Count; i++)
            Console.WriteLine("  " + datos[i]);
    }

    // Fase 1 (distribucion): reparte los registros del archivo original en dos
    // archivos auxiliares alternando bloques de "tamaño" registros.
    static void Distribuir(string original, string auxiliar1, string auxiliar2, int tamaño)
    {
        List<string> datos = Leer(original);
        List<string> parte1 = new List<string>();
        List<string> parte2 = new List<string>();
        bool alArchivo1 = false;

        for (int i = 0; i < datos.Count; i++)
        {
            if (i % tamaño == 0)
                alArchivo1 = !alArchivo1;

            if (alArchivo1)
                parte1.Add(datos[i]);
            else
                parte2.Add(datos[i]);
        }

        Escribir(auxiliar1, parte1);
        Escribir(auxiliar2, parte2);
    }

    // Fase 2 (mezcla): combina los bloques de ambos auxiliares de vuelta al
    // archivo original en bloques dobles ya ordenados por matricula.
    static void Mezclar(string auxiliar1, string auxiliar2, string original, int tamaño)
    {
        List<string> datos1 = Leer(auxiliar1);
        List<string> datos2 = Leer(auxiliar2);
        List<string> resultado = new List<string>();
        int i = 0;
        int j = 0;

        while (i < datos1.Count && j < datos2.Count)
        {
            int fin1 = Math.Min(i + tamaño, datos1.Count);
            int fin2 = Math.Min(j + tamaño, datos2.Count);

            while (i < fin1 && j < fin2)
            {
                if (Clave(datos1[i]) <= Clave(datos2[j]))
                {
                    resultado.Add(datos1[i]);
                    i++;
                }
                else
                {
                    resultado.Add(datos2[j]);
                    j++;
                }
            }
            while (i < fin1)
            {
                resultado.Add(datos1[i]);
                i++;
            }
            while (j < fin2)
            {
                resultado.Add(datos2[j]);
                j++;
            }
        }
        while (i < datos1.Count)
        {
            resultado.Add(datos1[i]);
            i++;
        }
        while (j < datos2.Count)
        {
            resultado.Add(datos2[j]);
            j++;
        }

        Escribir(original, resultado);
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 11. Ordenamiento de archivo de registros de alumnos (mezcla directa) ===");
        Console.WriteLine();

        string original = "alumnos.csv";
        string auxiliar1 = "auxiliar1.csv";
        string auxiliar2 = "auxiliar2.csv";

        CrearArchivo(original);
        Mostrar(original, "ARCHIVO ANTES DE ORDENAR");

        int registros = Leer(original).Count;
        int tamaño = 1;
        int pasadas = 0;

        // Cada pasada duplica el tamaño de las corridas hasta cubrir el archivo.
        while (tamaño < registros)
        {
            pasadas++;
            Console.WriteLine();
            Console.WriteLine("Pasada " + pasadas + ": distribucion en bloques de " + tamaño + " y mezcla de corridas");
            Distribuir(original, auxiliar1, auxiliar2, tamaño);
            Mezclar(auxiliar1, auxiliar2, original, tamaño);
            tamaño = tamaño * 2;
        }

        Mostrar(original, "ARCHIVO DESPUES DE ORDENAR");

        Console.WriteLine();
        Console.WriteLine("Pasadas realizadas: " + pasadas);
        Console.WriteLine("Registros del archivo: " + registros);
        Console.WriteLine("Archivos auxiliares utilizados: " + auxiliar1 + " y " + auxiliar2);
    }
}
