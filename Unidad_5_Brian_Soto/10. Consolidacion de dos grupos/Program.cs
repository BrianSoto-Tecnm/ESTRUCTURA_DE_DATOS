class Program
{
    static int comparaciones = 0;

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

    static int[] CapturarGrupo(string titulo)
    {
        int cantidad = LeerEntero("Cantidad de calificaciones del " + titulo + ": ", 1, 100);
        int[] calificaciones = new int[cantidad];
        for (int i = 0; i < calificaciones.Length; i++)
            calificaciones[i] = LeerEntero("  Calificacion " + (i + 1) + " (" + titulo + "): ", 0, 100);
        return calificaciones;
    }

    // Ordenamiento previo sencillo por insercion, una sola lista a la vez.
    static void OrdenarPorInsercion(int[] calificaciones)
    {
        for (int i = 1; i < calificaciones.Length; i++)
        {
            int actual = calificaciones[i];
            int j = i - 1;
            while (j >= 0 && calificaciones[j] > actual)
            {
                calificaciones[j + 1] = calificaciones[j];
                j--;
            }
            calificaciones[j + 1] = actual;
        }
    }

    static int[] Intercalar(int[] lista1, int[] lista2)
    {
        int[] resultado = new int[lista1.Length + lista2.Length];
        int i = 0;
        int j = 0;
        int k = 0;

        while (i < lista1.Length && j < lista2.Length)
        {
            comparaciones++;
            if (lista1[i] <= lista2[j])
            {
                resultado[k] = lista1[i];
                i++;
            }
            else
            {
                resultado[k] = lista2[j];
                j++;
            }
            k++;
        }

        while (i < lista1.Length)
        {
            resultado[k] = lista1[i];
            i++;
            k++;
        }

        while (j < lista2.Length)
        {
            resultado[k] = lista2[j];
            j++;
            k++;
        }

        return resultado;
    }

    static void Mostrar(int[] calificaciones, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        for (int i = 0; i < calificaciones.Length; i++)
            Console.Write(calificaciones[i] + "  ");
        Console.WriteLine();
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 10. Consolidacion de resultados de dos grupos ===");
        Console.WriteLine();

        int[] grupoA = CapturarGrupo("Grupo A");
        int[] grupoB = CapturarGrupo("Grupo B");

        Mostrar(grupoA, "GRUPO A ORIGINAL");
        Mostrar(grupoB, "GRUPO B ORIGINAL");

        OrdenarPorInsercion(grupoA);
        OrdenarPorInsercion(grupoB);

        Mostrar(grupoA, "GRUPO A ORDENADO");
        Mostrar(grupoB, "GRUPO B ORDENADO");

        comparaciones = 0;
        int[] consolidado = Intercalar(grupoA, grupoB);

        Mostrar(consolidado, "LISTA CONSOLIDADA ORDENADA");

        Console.WriteLine();
        Console.WriteLine("Comparaciones durante la intercalacion: " + comparaciones);
    }
}
