class Program
{
    static int comparaciones = 0;
    static int distribuciones = 0;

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
            datos[i] = LeerEntero("Numero no negativo " + (i + 1) + ": ", 0, 2000000000);
    }

    static void Generar(int[] datos)
    {
        Random azar = new Random();
        for (int i = 0; i < datos.Length; i++)
            datos[i] = azar.Next(0, 100000);
    }

    static int Maximo(int[] datos)
    {
        int maximo = datos[0];
        for (int i = 1; i < datos.Length; i++)
            if (datos[i] > maximo)
                maximo = datos[i];
        return maximo;
    }

    // Distribuye los numeros segun el digito de la posicion actual usando un
    // arreglo auxiliar de 10 conteos (distribucion estable sin comparar claves).
    static void DistribuirPorDigito(int[] datos, long posicion)
    {
        int n = datos.Length;
        int[] salida = new int[n];
        int[] conteo = new int[10];

        for (int i = 0; i < n; i++)
        {
            int digito = (int)((datos[i] / posicion) % 10);
            conteo[digito]++;
        }

        for (int i = 1; i < 10; i++)
            conteo[i] = conteo[i] + conteo[i - 1];

        for (int i = n - 1; i >= 0; i--)
        {
            int digito = (int)((datos[i] / posicion) % 10);
            salida[conteo[digito] - 1] = datos[i];
            conteo[digito]--;
        }

        for (int i = 0; i < n; i++)
            datos[i] = salida[i];

        distribuciones++;
    }

    static void Radix(int[] datos)
    {
        comparaciones = 0;
        distribuciones = 0;

        int maximo = Maximo(datos);

        // Primera pasada: unidades (posicion 1), luego decenas (posicion 10),
        // despues centenas (posicion 100), miles, diez mil, y asi hasta que la
        // posicion sea mayor que el numero mas grande del arreglo.
        for (long posicion = 1; maximo / posicion > 0; posicion = posicion * 10)
        {
            DistribuirPorDigito(datos, posicion);

            if (posicion == 1)
                Console.WriteLine("  Pasada de UNIDADES terminada");
            else if (posicion == 10)
                Console.WriteLine("  Pasada de DECENAS terminada");
            else if (posicion == 100)
                Console.WriteLine("  Pasada de CENTENAS terminada");
            else
                Console.WriteLine("  Pasada de posicion " + posicion + " terminada");
        }
    }

    static void Mostrar(int[] datos, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        for (int i = 0; i < datos.Length; i++)
            Console.Write(datos[i] + "  ");
        Console.WriteLine();
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 7. Ordenamiento de numeros de identificacion (Radix Sort) ===");
        Console.WriteLine();

        int opcion = LeerEntero("1) Capturar numeros\n2) Generar numeros\nOpcion: ", 1, 2);
        int cantidad = LeerEntero("Cantidad de numeros: ", 2, 100);

        int[] datos = new int[cantidad];
        if (opcion == 1)
            Capturar(datos);
        else
            Generar(datos);

        Mostrar(datos, "NUMEROS ANTES DEL ORDENAMIENTO");

        Radix(datos);

        Mostrar(datos, "NUMEROS DESPUES DEL ORDENAMIENTO (ascendente)");

        Console.WriteLine();
        Console.WriteLine("Distribuciones por digito realizadas: " + distribuciones);
        Console.WriteLine("Comparaciones entre claves: " + comparaciones + " (Radix no compara claves completas)");
    }
}
