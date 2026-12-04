class Program
{
    static int comparaciones = 0;
    static int movimientos = 0;

    // Fase 1: cuenta cuantos registros tienen cada digito (0 a 9) en la posicion actual.
    static int[] ContarDigitos(int[] folios, long posicion)
    {
        int[] conteo = new int[10];
        for (int i = 0; i < folios.Length; i++)
        {
            int digito = (int)((folios[i] / posicion) % 10);
            conteo[digito]++;
        }
        return conteo;
    }

    // Fase 2: convierte los conteos en posiciones de destino sumando acumuladamente.
    static void Acumular(int[] conteo)
    {
        for (int i = 1; i < 10; i++)
            conteo[i] = conteo[i] + conteo[i - 1];
    }

    // Fase 3: distribuye cada venta en el arreglo auxiliar segun su digito.
    // Se recorre de atras hacia adelante para conservar la estabilidad y con
    // ella la correspondencia folio - cantidad - descripcion.
    static void DistribuirPorDigito(int[] folios, int[] cantidades, string[] descripciones, long posicion)
    {
        int n = folios.Length;
        int[] foliosAux = new int[n];
        int[] cantidadesAux = new int[n];
        string[] descripcionesAux = new string[n];
        int[] conteo = ContarDigitos(folios, posicion);
        Acumular(conteo);

        for (int i = n - 1; i >= 0; i--)
        {
            comparaciones++;
            int digito = (int)((folios[i] / posicion) % 10);
            int destino = conteo[digito] - 1;
            foliosAux[destino] = folios[i];
            cantidadesAux[destino] = cantidades[i];
            descripcionesAux[destino] = descripciones[i];
            conteo[digito]--;
            movimientos++;
        }

        // Fase 4: copia el arreglo auxiliar de vuelta al arreglo original.
        for (int i = 0; i < n; i++)
        {
            folios[i] = foliosAux[i];
            cantidades[i] = cantidadesAux[i];
            descripciones[i] = descripcionesAux[i];
            movimientos++;
        }
    }

    static void Radix(int[] folios, int[] cantidades, string[] descripciones)
    {
        comparaciones = 0;
        movimientos = 0;

        int maximo = folios[0];
        for (int i = 1; i < folios.Length; i++)
            if (folios[i] > maximo)
                maximo = folios[i];

        // Primera pasada por las UNIDADES, luego por las DECENAS, despues por
        // las CENTENAS, y asi sucesivamente hasta la posicion mas alta.
        for (long posicion = 1; maximo / posicion > 0; posicion = posicion * 10)
        {
            DistribuirPorDigito(folios, cantidades, descripciones, posicion);

            if (posicion == 1)
                Console.WriteLine("  Pasada por las UNIDADES terminada");
            else if (posicion == 10)
                Console.WriteLine("  Pasada por las DECENAS terminada");
            else if (posicion == 100)
                Console.WriteLine("  Pasada por las CENTENAS terminada");
            else
                Console.WriteLine("  Pasada por la posicion " + posicion + " terminada");
        }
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

    static void Capturar(int[] folios, int[] cantidades, string[] descripciones)
    {
        for (int i = 0; i < folios.Length; i++)
        {
            Console.WriteLine("Venta " + (i + 1));
            folios[i] = LeerEntero("  Folio (numero no negativo): ", 0, 2000000000);
            cantidades[i] = LeerEntero("  Cantidad vendida: ", 1, 100000);
            Console.Write("  Descripcion: ");
            string texto = Console.ReadLine() ?? "";
            if (texto.Trim() == "")
                texto = "Sin descripcion";
            descripciones[i] = texto;
        }
    }

    static void Generar(int[] folios, int[] cantidades, string[] descripciones)
    {
        string[] productos = { "Papel", "Tinta", "Cartucho", "Cuaderno", "Lapiz", "Folder", "Resma", "Carpeta" };
        Random azar = new Random();
        for (int i = 0; i < folios.Length; i++)
        {
            folios[i] = azar.Next(1, 99999);
            cantidades[i] = azar.Next(1, 50);
            descripciones[i] = productos[azar.Next(0, productos.Length)];
        }
    }

    static void Mostrar(int[] folios, int[] cantidades, string[] descripciones, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        Console.WriteLine("  " + "Folio".PadRight(10) + "Cantidad".PadRight(12) + "Descripcion");
        for (int i = 0; i < folios.Length; i++)
            Console.WriteLine("  " + folios[i].ToString().PadRight(10) + cantidades[i].ToString().PadRight(12) + descripciones[i]);
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 8. Ordenamiento de registros de ventas por folio (Radix Sort) ===");
        Console.WriteLine();

        int opcion = LeerEntero("1) Capturar ventas\n2) Generar ventas\nOpcion: ", 1, 2);
        int cantidad = LeerEntero("Cantidad de ventas: ", 2, 100);

        int[] folios = new int[cantidad];
        int[] cantidades = new int[cantidad];
        string[] descripciones = new string[cantidad];

        if (opcion == 1)
            Capturar(folios, cantidades, descripciones);
        else
            Generar(folios, cantidades, descripciones);

        Mostrar(folios, cantidades, descripciones, "VENTAS ANTES DEL ORDENAMIENTO");

        Radix(folios, cantidades, descripciones);

        Mostrar(folios, cantidades, descripciones, "VENTAS ORDENADAS POR FOLIO (ascendente)");

        Console.WriteLine();
        Console.WriteLine("Comparaciones realizadas: " + comparaciones);
        Console.WriteLine("Movimientos realizados: " + movimientos);

        Console.WriteLine();
        Console.WriteLine("EXPLICACION DEL ALGORITMO");
        Console.WriteLine("Radix Sort no compara folios completos: reparte las ventas en 10 baldes");
        Console.WriteLine("segun el digito de la posicion que se esta procesando (unidades, decenas,");
        Console.WriteLine("centenas, etc.). En cada pasada usa un arreglo de conteo de 10 posiciones");
        Console.WriteLine("para saber donde va cada registro, lo coloca en un arreglo auxiliar y lo");
        Console.WriteLine("regresa al arreglo original. Como las pasadas van de menor a mayor digito,");
        Console.WriteLine("al terminar la ultima pasada los folios quedan ordenados y la asociacion");
        Console.WriteLine("folio - cantidad - descripcion se conserva.");
        Console.WriteLine("Limitacion: solo funciona con claves numericas no negativas.");
    }
}
