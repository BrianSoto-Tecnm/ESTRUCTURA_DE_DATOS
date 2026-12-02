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

    static void Capturar(int[] matriculas)
    {
        for (int i = 0; i < matriculas.Length; i++)
            matriculas[i] = LeerEntero("Matricula " + (i + 1) + ": ", 0, 999999999);
    }

    static void Generar(int[] matriculas)
    {
        Random azar = new Random();
        for (int i = 0; i < matriculas.Length; i++)
            matriculas[i] = azar.Next(100000, 999999);
    }

    static void ShellSort(int[] matriculas)
    {
        comparaciones = 0;
        movimientos = 0;

        int n = matriculas.Length;
        int gap = n / 2;

        while (gap > 0)
        {
            for (int i = gap; i < n; i++)
            {
                int temporal = matriculas[i];
                int j = i;

                while (j >= gap)
                {
                    comparaciones++;
                    if (matriculas[j - gap] > temporal)
                    {
                        matriculas[j] = matriculas[j - gap];
                        movimientos++;
                        j = j - gap;
                    }
                    else
                        break;
                }

                matriculas[j] = temporal;
                movimientos++;
            }

            gap = gap / 2;
        }
    }

    static void Mostrar(int[] matriculas, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        for (int i = 0; i < matriculas.Length; i++)
            Console.Write(matriculas[i] + "  ");
        Console.WriteLine();
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 6. Organizacion de numeros de matricula (ShellSort) ===");

        string repetir = "1";
        while (repetir == "1")
        {
            Console.WriteLine();
            int opcion = LeerEntero("1) Capturar matriculas\n2) Generar matriculas\nOpcion: ", 1, 2);
            int cantidad = LeerEntero("Cantidad de matriculas (minimo 15): ", 15, 200);

            int[] matriculas = new int[cantidad];

            if (opcion == 1)
                Capturar(matriculas);
            else
                Generar(matriculas);

            Mostrar(matriculas, "MATRICULAS ORIGINALES");

            ShellSort(matriculas);

            Mostrar(matriculas, "MATRICULAS ORDENADAS (ShellSort)");

            Console.WriteLine();
            Console.WriteLine("Comparaciones realizadas: " + comparaciones);
            Console.WriteLine("Movimientos realizados: " + movimientos);

            Console.WriteLine();
            repetir = LeerEntero("1) Repetir con otra serie de datos\n2) Salir\nOpcion: ", 1, 2).ToString();
        }
    }
}
