class Program
{
    static int comparaciones = 0;
    static int intercambios = 0;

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

    static void Capturar(string[] nombres, int[] calificaciones)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.Write("Nombre del estudiante " + (i + 1) + ": ");
            string nombre = Console.ReadLine() ?? "";
            if (nombre.Trim() == "")
                nombre = "Estudiante " + (i + 1);
            nombres[i] = nombre;
            calificaciones[i] = LeerEntero("Calificacion (0 a 100): ", 0, 100);
        }
    }

    static void Generar(string[] nombres, int[] calificaciones)
    {
        Random azar = new Random();
        for (int i = 0; i < nombres.Length; i++)
        {
            nombres[i] = "Estudiante " + (i + 1);
            calificaciones[i] = azar.Next(0, 101);
        }
    }

    static void Burbuja(string[] nombres, int[] calificaciones, bool ascendente)
    {
        comparaciones = 0;
        intercambios = 0;

        for (int i = 0; i < calificaciones.Length - 1; i++)
        {
            for (int j = 0; j < calificaciones.Length - 1 - i; j++)
            {
                comparaciones++;

                bool hayQueIntercambiar = ascendente
                    ? calificaciones[j] > calificaciones[j + 1]
                    : calificaciones[j] < calificaciones[j + 1];

                if (hayQueIntercambiar)
                {
                    int calificacionTemp = calificaciones[j];
                    calificaciones[j] = calificaciones[j + 1];
                    calificaciones[j + 1] = calificacionTemp;

                    string nombreTemp = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = nombreTemp;

                    intercambios++;
                }
            }
        }
    }

    static void Mostrar(string[] nombres, int[] calificaciones, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        for (int i = 0; i < nombres.Length; i++)
            Console.WriteLine("  " + nombres[i].PadRight(20) + " " + calificaciones[i]);
    }

    static void Estadisticas(int[] calificaciones)
    {
        int suma = 0;
        int mayor = calificaciones[0];
        int menor = calificaciones[0];

        for (int i = 0; i < calificaciones.Length; i++)
        {
            suma = suma + calificaciones[i];
            if (calificaciones[i] > mayor) mayor = calificaciones[i];
            if (calificaciones[i] < menor) menor = calificaciones[i];
        }

        Console.WriteLine();
        Console.WriteLine("Promedio del grupo: " + (double)suma / calificaciones.Length);
        Console.WriteLine("Calificacion mas alta: " + mayor);
        Console.WriteLine("Calificacion mas baja: " + menor);
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 1. Ordenamiento y estadisticas de calificaciones (Burbuja) ===");
        Console.WriteLine();

        int opcion = LeerEntero("1) Capturar calificaciones\n2) Generar calificaciones\nOpcion: ", 1, 2);
        int cantidad = LeerEntero("Cantidad de estudiantes: ", 1, 100);

        string[] nombres = new string[cantidad];
        int[] calificaciones = new int[cantidad];

        if (opcion == 1)
            Capturar(nombres, calificaciones);
        else
            Generar(nombres, calificaciones);

        Mostrar(nombres, calificaciones, "LISTA ORIGINAL");

        int orden = LeerEntero("1) Ordenar de menor a mayor\n2) Ordenar de mayor a menor\nOpcion: ", 1, 2);
        Burbuja(nombres, calificaciones, orden == 1);

        Mostrar(nombres, calificaciones, "LISTA ORDENADA (algoritmo Burbuja)");
        Estadisticas(calificaciones);

        Console.WriteLine();
        Console.WriteLine("Comparaciones realizadas: " + comparaciones);
        Console.WriteLine("Intercambios realizados: " + intercambios);
    }
}
