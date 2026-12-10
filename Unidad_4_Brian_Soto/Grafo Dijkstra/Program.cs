// ==================================================================
// PROYECTO 2. GRAFO PONDERADO Y ALGORITMO DIJKSTRA
// Grafo no dirigido ponderado de 5 ciudades (Durango, Gomez
// Palacio, Lerdo, Torreon y Zacatecas) representado con una matriz
// de adyacencia donde -1 indica que no hay arista directa.
// Funciones con menu: mostrar la matriz de adyacencia y buscar el
// camino mas corto entre dos ciudades. El algoritmo Dijkstra guarda
// las distancias, las ciudades visitadas y la ciudad anterior en el
// camino; en cada ciclo elige la ciudad no visitada con menor
// distancia y relaja sus aristas. Al final se reconstruye la ruta
// de forma recursiva y se muestra la distancia total en kilometros.
// ==================================================================
using System;

class Grafo
{
    private int [,] matriz;
    private string [ ] ciudades;
    private int cantidad;

    public Grafo()
    {
        cantidad = 5;
        ciudades = new string[]
        {
            "Durango",
            "Gómez Palacio",
            "Lerdo",
            "Torreón",
            "zacatecas",
        };

        matriz = new int [cantidad, cantidad];
        
        for (int i = 0; i < cantidad; i++)
        {
            for (int j = 0; j < cantidad; j++)
            {
                matriz[i, j] = i == j ? 0 : -1;
            }
        }
        
        AgregarArista(0, 1, 220);
        AgregarArista(1, 2, 10);
        AgregarArista(1, 3, 20);    
        AgregarArista(0, 4, 290);
        AgregarArista(4, 3, 310);
        AgregarArista(2, 3, 15);
    }

    public void AgregarArista(int origen, int destino, int peso)
    {
        matriz[origen, destino] = peso;
        matriz[destino, origen] = peso;
    }

    public void MostrarGrafo()
    {
        Console.WriteLine("------Matriz de adyacencia:------");
        for (int i = 0; i < cantidad; i++)
        {
            for (int j = 0; j < cantidad; j++)
            {
                Console.Write(matriz[i, j].ToString().PadLeft(6));
            }
            Console.WriteLine();
        }
    }

    public void Dijkstra(int inicio, int destino)
    {
        int[] distancia = new int[cantidad];
        bool[] visitado = new bool[cantidad];
        int[] anterior = new int[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            distancia[i] = int.MaxValue;
            anterior[i] = -1;
        }

        distancia[inicio] = 0;

        for (int i = 0; i < cantidad; i++)
        {
            int actual = -1;
            int menor = int.MaxValue;

            for (int j = 0; j < cantidad; j++)
            {
                if (!visitado[j] && distancia[j] < menor)
                {
                    menor = distancia[j];
                    actual = j;
                }
            }

            if (actual == -1)
                break;

            visitado[actual] = true;

            for (int j = 0; j < cantidad; j++)
            {
                if (matriz[actual, j] > 0 && !visitado[j])
                {
                    int nuevaDistancia =
                        distancia[actual] + matriz[actual, j];

                    if (nuevaDistancia < distancia[j])
                    {
                        distancia[j] = nuevaDistancia;
                        anterior[j] = actual;
                    }
                }
            }
        }

        if (distancia[destino] == int.MaxValue)
        {
            Console.WriteLine("No existe una ruta.");
            return;
        }

        Console.WriteLine("\n=== RESULTADO DIJKSTRA ===");
        Console.WriteLine("Distancia minima: " +
            distancia[destino] + " km");

        Console.Write("Ruta: ");

        MostrarRuta(anterior, destino);
        Console.WriteLine();
    }

    private void MostrarRuta(int[] anterior, int destino)
    {
        if (anterior[destino] != -1)
            MostrarRuta(anterior, anterior[destino]);

        Console.Write(ciudades[destino] + " ");
    }

    public void MostrarCiudades()
    {
        Console.WriteLine("\nCiudades disponibles:");

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine(i + " - " + ciudades[i]);
        }
    }
}

class Program
{
    static void Main()
    {
        Grafo grafo = new Grafo();

        int opcion, origen, destino;

        do
        {
            Console.WriteLine("\n=== GRAFO Y DIJKSTRA ===");
            Console.WriteLine("1. Mostrar grafo");
            Console.WriteLine("2. Buscar camino mas corto");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opcion invalida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    grafo.MostrarGrafo();
                    break;

                case 2:
                    grafo.MostrarCiudades();

                    Console.Write("Ciudad de origen: ");
                    if (!int.TryParse(Console.ReadLine(), out origen))
                    {
                        Console.WriteLine("Origen invalido.");
                        break;
                    }

                    Console.Write("Ciudad de destino: ");
                    if (!int.TryParse(Console.ReadLine(), out destino))
                    {
                        Console.WriteLine("Destino invalido.");
                        break;
                    }

                    if (origen >= 0 && origen < 5 &&
                        destino >= 0 && destino < 5)
                    {
                        grafo.Dijkstra(origen, destino);
                    }
                    else
                    {
                        Console.WriteLine("Seleccione una ciudad valida.");
                    }

                    break;
            }

        } while (opcion != 3);
    }
}