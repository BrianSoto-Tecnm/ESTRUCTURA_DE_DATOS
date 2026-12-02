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

    static void GenerarArchivo(string ruta, int cantidad)
    {
        string[] conceptos = { "Deposito", "Retiro", "Transferencia", "Pago", "Cargo" };
        Random azar = new Random();
        List<string> datos = new List<string>();

        for (int i = 0; i < cantidad; i++)
            datos.Add(azar.Next(100000, 999999) + "," + conceptos[azar.Next(0, conceptos.Length)] + "," + azar.Next(1, 9999));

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

    // Fase 1: distribucion de registros en dos archivos auxiliares por bloques crecientes.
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

    // Fase 2: mezcla de corridas de longitud creciente por numero de operacion.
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
        Console.WriteLine("=== Programa 12. Ordenamiento externo de transacciones (mezcla directa) ===");
        Console.WriteLine();

        string original = "transacciones.csv";
        string auxiliar1 = "auxiliar1.csv";
        string auxiliar2 = "auxiliar2.csv";

        int cantidad = LeerEntero("Tamaño del archivo de transacciones (2 a 5000): ", 2, 5000);
        GenerarArchivo(original, cantidad);

        Mostrar(original, "ARCHIVO ANTES DE ORDENAR", 20);

        int registros = Leer(original).Count;
        int tamaño = 1;
        int pasadas = 0;
        int registrosProcesados = 0;

        while (tamaño < registros)
        {
            pasadas++;
            registrosProcesados = registrosProcesados + registros * 3;
            Console.WriteLine();
            Console.WriteLine("Pasada " + pasadas + ": corridas de tamaño " + tamaño + " -> corridas de tamaño " + (tamaño * 2));
            Distribuir(original, auxiliar1, auxiliar2, tamaño);
            Mezclar(auxiliar1, auxiliar2, original, tamaño);
            tamaño = tamaño * 2;
        }

        Mostrar(original, "ARCHIVO DESPUES DE ORDENAR", 20);

        Console.WriteLine();
        Console.WriteLine("Numero de pasadas: " + pasadas);
        Console.WriteLine("Registros del archivo: " + registros);
        Console.WriteLine("Registros procesados (lecturas y escrituras): " + registrosProcesados);
        Console.WriteLine("Archivos auxiliares: " + auxiliar1 + " y " + auxiliar2);
    }
}
