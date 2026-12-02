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

    static void Capturar(string[] nombres, int[] puntos)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.Write("Participante " + (i + 1) + ": ");
            string nombre = Console.ReadLine() ?? "";
            if (nombre.Trim() == "")
                nombre = "Participante " + (i + 1);
            nombres[i] = nombre;
            puntos[i] = LeerEntero("  Puntuacion: ", 0, 10000);
        }
    }

    static void Generar(string[] nombres, int[] puntos)
    {
        Random azar = new Random();
        for (int i = 0; i < nombres.Length; i++)
        {
            nombres[i] = "Participante " + (i + 1);
            puntos[i] = azar.Next(0, 101);
        }
    }

    static void Intercambiar(string[] nombres, int[] puntos, int a, int b)
    {
        int puntoTemp = puntos[a];
        puntos[a] = puntos[b];
        puntos[b] = puntoTemp;

        string nombreTemp = nombres[a];
        nombres[a] = nombres[b];
        nombres[b] = nombreTemp;

        intercambios++;
    }

    static int Particionar(string[] nombres, int[] puntos, int izquierda, int derecha)
    {
        int pivote = puntos[derecha];
        int posicion = izquierda - 1;

        for (int j = izquierda; j < derecha; j++)
        {
            comparaciones++;
            if (puntos[j] >= pivote)
            {
                posicion++;
                Intercambiar(nombres, puntos, posicion, j);
            }
        }

        Intercambiar(nombres, puntos, posicion + 1, derecha);
        return posicion + 1;
    }

    static void Quicksort(string[] nombres, int[] puntos, int izquierda, int derecha)
    {
        if (izquierda >= derecha)
            return;

        int medio = Particionar(nombres, puntos, izquierda, derecha);
        Quicksort(nombres, puntos, izquierda, medio - 1);
        Quicksort(nombres, puntos, medio + 1, derecha);
    }

    static void Mostrar(string[] nombres, int[] puntos, string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
        for (int i = 0; i < nombres.Length; i++)
            Console.WriteLine("  " + nombres[i].PadRight(20) + " " + puntos[i] + " puntos");
    }

    static void Main()
    {
        Console.WriteLine("=== Programa 4. Ranking deportivo (Quicksort) ===");
        Console.WriteLine();

        int cantidad = LeerEntero("Cantidad de participantes: ", 2, 100);
        string[] nombres = new string[cantidad];
        int[] puntos = new int[cantidad];

        int opcion = LeerEntero("1) Capturar participantes\n2) Generar participantes\nOpcion: ", 1, 2);
        if (opcion == 1)
            Capturar(nombres, puntos);
        else
            Generar(nombres, puntos);

        Mostrar(nombres, puntos, "DATOS ANTES DEL ORDENAMIENTO");

        comparaciones = 0;
        intercambios = 0;
        Quicksort(nombres, puntos, 0, puntos.Length - 1);

        Console.WriteLine();
        Console.WriteLine("RANKING (de mayor a menor)");
        for (int i = 0; i < nombres.Length; i++)
            Console.WriteLine("  " + (i + 1) + ". " + nombres[i].PadRight(20) + " " + puntos[i] + " puntos");

        Console.WriteLine();
        Console.WriteLine("Comparaciones realizadas: " + comparaciones);
        Console.WriteLine("Intercambios realizados: " + intercambios);
    }
}
