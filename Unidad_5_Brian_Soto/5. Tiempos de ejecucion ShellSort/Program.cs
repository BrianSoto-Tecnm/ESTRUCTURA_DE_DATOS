class Program
{
    static int comparaciones = 0;
    static int movimientos = 0;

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

    static double LeerDecimal(string mensaje, double minimo, double maximo)
    {
        double valor;
        while (true)
        {
            Console.Write(mensaje);
            if (double.TryParse(Console.ReadLine(), out valor) && valor >= minimo && valor <= maximo)
                return valor;
            Console.WriteLine("Dato no valido, intente de nuevo.");
        }
    }

    static void Capturar(string[] programas, double[] tiempos)
    {
        for (int i = 0; i < programas.Length; i++)
        {
            Console.Write("Nombre del programa " + (i + 1) + ": ");
            string nombre = Console.ReadLine() ?? "";
            if (nombre.Trim() == "")
                nombre = "Programa " + (i + 1);
            programas[i] = nombre;
            tiempos[i] = LeerDecimal("  Tiempo de ejecucion (ms): ", 0, 1000000);
        }
    }

    static void Generar(string[] programas, double[] tiempos)
    {
        Random azar = new Random();
        for (int i = 0; i < programas.Length; i++)
        {
            programas[i] = "Programa " + (i + 1);
            tiempos[i] = Math.Round(azar.Next(1, 500) + azar.NextDouble(), 3);
        }
    }

    // ShellSort: se ordena por insercion usando intervalos (gaps) que se reducen a la mitad.
    static void ShellSort(string[] programas, double[] tiempos)
    {
        comparaciones = 0;
        movimientos = 0;

        int n = tiempos.Length;
        int gap = n / 2;

        while (gap > 0)
        {
            for (int i = gap; i < n; i++)
            {
                double tiempoTemporal = tiempos[i];
                string programaTemporal = programas[i];
                int j = i;

                while (j >= gap)
                {
                    comparaciones++;
                    if (tiempos[j - gap] > tiempoTemporal)
                    {
                        tiempos[j] = tiempos[j - gap];
                        programas[j] = programas[j - gap];
                        movimientos++;
                        j = j - gap;
                    }
                    else
                        break;
                }

                tiempos[j] = tiempoTemporal;
                programas[j] = programaTemporal;
                movimientos++;
            }

            Console.WriteLine("  Gap utilizado: " + gap);
            gap = gap / 2;
        }
    }

    static void Mostrar(string[] programas, double[] tiempos, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        for (int i = 0; i < programas.Length; i++)
            Console.WriteLine("  " + programas[i].PadRight(20) + " " + tiempos[i] + " ms");
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 5. Ordenamiento de tiempos de ejecucion (ShellSort) ===");
        Console.WriteLine();

        int opcion = LeerEntero("1) Capturar tiempos\n2) Generar tiempos\nOpcion: ", 1, 2);
        int cantidad = LeerEntero("Cantidad de mediciones: ", 2, 100);

        string[] programas = new string[cantidad];
        double[] tiempos = new double[cantidad];

        if (opcion == 1)
            Capturar(programas, tiempos);
        else
            Generar(programas, tiempos);

        Mostrar(programas, tiempos, "LISTA ORIGINAL");

        Console.WriteLine();
        Console.WriteLine("Secuencia de intervalos:");
        ShellSort(programas, tiempos);

        Mostrar(programas, tiempos, "LISTA ORDENADA (ShellSort)");

        Console.WriteLine();
        Console.WriteLine("Comparaciones realizadas: " + comparaciones);
        Console.WriteLine("Movimientos realizados: " + movimientos);
    }
}
