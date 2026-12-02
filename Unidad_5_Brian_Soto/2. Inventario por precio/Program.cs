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

    static void Registrar(string[] nombres, double[] precios)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine("Producto " + (i + 1));
            Console.Write("  Nombre: ");
            string nombre = Console.ReadLine() ?? "";
            if (nombre.Trim() == "")
                nombre = "Producto " + (i + 1);
            nombres[i] = nombre;
            precios[i] = LeerDecimal("  Precio: ", 0, 1000000);
        }
    }

    static void Generar(string[] nombres, double[] precios)
    {
        Random azar = new Random();
        for (int i = 0; i < nombres.Length; i++)
        {
            nombres[i] = "Producto " + (i + 1);
            precios[i] = Math.Round(azar.Next(5, 5000) + azar.NextDouble(), 2);
        }
    }

    static void Burbuja(string[] nombres, double[] precios)
    {
        comparaciones = 0;
        intercambios = 0;

        for (int i = 0; i < precios.Length - 1; i++)
        {
            for (int j = 0; j < precios.Length - 1 - i; j++)
            {
                comparaciones++;
                if (precios[j] > precios[j + 1])
                {
                    double precioTemp = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = precioTemp;

                    string nombreTemp = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = nombreTemp;

                    intercambios++;
                }
            }
        }
    }

    static void Mostrar(string[] nombres, double[] precios, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        for (int i = 0; i < nombres.Length; i++)
            Console.WriteLine("  " + nombres[i].PadRight(20) + " $" + precios[i]);
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 2. Ordenamiento de inventario por precio (Burbuja) ===");
        Console.WriteLine();

        int opcion = LeerEntero("1) Registrar productos\n2) Generar productos\nOpcion: ", 1, 2);
        int cantidad = LeerEntero("Cantidad de productos (minimo 10): ", 10, 100);

        string[] nombres = new string[cantidad];
        double[] precios = new double[cantidad];

        if (opcion == 1)
            Registrar(nombres, precios);
        else
            Generar(nombres, precios);

        Mostrar(nombres, precios, "INVENTARIO ORIGINAL");

        Burbuja(nombres, precios);

        Mostrar(nombres, precios, "INVENTARIO ORDENADO POR PRECIO (ascendente)");

        Console.WriteLine();
        Console.WriteLine("Producto mas barato: " + nombres[0] + "  $" + precios[0]);
        Console.WriteLine("Producto mas caro:    " + nombres[cantidad - 1] + "  $" + precios[cantidad - 1]);

        Console.WriteLine();
        Console.WriteLine("Comparaciones realizadas: " + comparaciones);
        Console.WriteLine("Intercambios realizados: " + intercambios);
    }
}
