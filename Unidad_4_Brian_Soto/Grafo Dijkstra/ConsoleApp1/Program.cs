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

    
}