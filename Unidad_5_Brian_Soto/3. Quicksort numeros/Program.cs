class Program
{
    static int comparaciones = 0;
    static int llamadas = 0;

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

    static void Capturar(int[] datos)
    {
        for (int i = 0; i < datos.Length; i++)
            datos[i] = LeerEntero("Dato " + (i + 1) + ": ", -99999, 99999);
    }

    static void Generar(int[] datos)
    {
        Random azar = new Random();
        for (int i = 0; i < datos.Length; i++)
            datos[i] = azar.Next(-1000, 1001);
    }

    static void Intercambiar(int[] datos, int a, int b)
    {
        int temporal = datos[a];
        datos[a] = datos[b];
        datos[b] = temporal;
    }

    // Particion: coloca el pivote en su lugar final, a la izquierda quedan los
    // menores o iguales y a la derecha los mayores.
    static int Particionar(int[] datos, int izquierda, int derecha)
    {
        int pivote = datos[derecha];
        int posicion = izquierda - 1;

        for (int j = izquierda; j < derecha; j++)
        {
            comparaciones++;
            if (datos[j] <= pivote)
            {
                posicion++;
                Intercambiar(datos, posicion, j);
            }
        }

        Intercambiar(datos, posicion + 1, derecha);
        return posicion + 1;
    }

    // Divide y vencera: cada llamada resuelve un subarreglo mas pequeño.
    static void Quicksort(int[] datos, int izquierda, int derecha)
    {
        llamadas++;
        if (izquierda >= derecha)
            return;

        int medio = Particionar(datos, izquierda, derecha);
        Quicksort(datos, izquierda, medio - 1);
        Quicksort(datos, medio + 1, derecha);
    }

    static void Mostrar(int[] datos, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        for (int i = 0; i < datos.Length; i++)
            Console.Write(datos[i] + " ");
        Console.WriteLine();
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 3. Clasificacion de numeros con Quicksort ===");
        Console.WriteLine();

        int cantidad = LeerEntero("Cantidad de numeros enteros: ", 2, 100);
        int[] datos = new int[cantidad];

        int opcion = LeerEntero("1) Capturar numeros\n2) Generar numeros\nOpcion: ", 1, 2);
        if (opcion == 1)
            Capturar(datos);
        else
            Generar(datos);

        Mostrar(datos, "DATOS ANTES DEL ORDENAMIENTO");

        comparaciones = 0;
        llamadas = 0;
        Quicksort(datos, 0, datos.Length - 1);

        Mostrar(datos, "DATOS DESPUES DEL ORDENAMIENTO (ascendente)");

        Console.WriteLine();
        Console.WriteLine("Comparaciones realizadas: " + comparaciones);
        Console.WriteLine("Llamadas recursivas: " + llamadas);
    }
}
