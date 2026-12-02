class Program
{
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

    static int[] CapturarLista(string titulo)
    {
        int cantidad = LeerEntero("Cantidad de datos de " + titulo + ": ", 1, 100);
        int[] lista = new int[cantidad];

        while (true)
        {
            for (int i = 0; i < lista.Length; i++)
                lista[i] = LeerEntero("  Dato " + (i + 1) + " de " + titulo + ": ", -99999, 99999);

            bool ordenada = true;
            for (int i = 1; i < lista.Length; i++)
                if (lista[i - 1] > lista[i])
                    ordenada = false;

            if (ordenada)
                return lista;

            Console.WriteLine("La lista debe estar ordenada de menor a mayor, capturela de nuevo.");
        }
    }

    // Intercalacion: recorre ambas listas con indices y va tomando siempre el
    // elemento menor, sin volver a ordenar el conjunto completo.
    static int[] Intercalar(int[] lista1, int[] lista2)
    {
        int[] resultado = new int[lista1.Length + lista2.Length];
        int i = 0;
        int j = 0;
        int k = 0;

        while (i < lista1.Length && j < lista2.Length)
        {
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

    static void Mostrar(int[] lista, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        for (int i = 0; i < lista.Length; i++)
            Console.Write(lista[i] + "  ");
        Console.WriteLine();
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 9. Intercalacion de dos listas ordenadas ===");
        Console.WriteLine();

        int[] lista1 = CapturarLista("lista 1");
        int[] lista2 = CapturarLista("lista 2");

        Mostrar(lista1, "LISTA 1 DE ENTRADA");
        Mostrar(lista2, "LISTA 2 DE ENTRADA");

        int[] resultado = Intercalar(lista1, lista2);

        Mostrar(resultado, "LISTA RESULTANTE ORDENADA");
    }
}
