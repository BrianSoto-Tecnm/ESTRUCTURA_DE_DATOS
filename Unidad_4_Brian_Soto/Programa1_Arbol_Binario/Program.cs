// ==================================================================
// PROYECTO 1. ARBOL BINARIO DE BUSQUEDA
// Arbol binario de busqueda con las clases Nodo y ArbolBinario.
// Funciones con menu: insertar un dato (los menores van a la
// izquierda y los mayores a la derecha, sin duplicados), buscar un
// dato de forma iterativa, eliminar un dato (si el nodo tiene dos
// hijos se sustituye por su sucesor, el nodo mas a la izquierda del
// subarbol derecho) y mostrar los tres recorridos: PreOrden (raiz,
// izquierdo, derecho), InOrden (izquierdo, raiz, derecho) y
// PostOrden (izquierdo, derecho, raiz).
// ==================================================================
using System;

class Nodo
{
    public int Dato;
    public Nodo Izquierdo;
    public Nodo Derecho;

    public Nodo(int dato)
    {
        Dato = dato;
        Izquierdo = null;
        Derecho = null;
    }
}

class ArbolBinario
{
    public Nodo Raiz;

    public void Insertar(int dato)
    {
        Raiz = InsertarNodo(Raiz, dato);
    }

    //Insertar nodo
    private Nodo InsertarNodo(Nodo actual, int dato)
    {
        if (actual == null)
            return new Nodo(dato);

        if (dato < actual.Dato)
            actual.Izquierdo = InsertarNodo(actual.Izquierdo, dato);
        else if (dato > actual.Dato)
            actual.Derecho = InsertarNodo(actual.Derecho, dato);
        else
            Console.WriteLine("El dato ya existe");
        return actual;
    }

    //Buscar
    public bool Buscar(int dato)
    {
        Nodo actual = Raiz;
        while (actual != null)
        {
            if (dato == actual.Dato)
                return true;
            if (dato <= actual.Dato)
                actual = actual.Izquierdo;
            else
                actual = actual.Derecho;
        }
        return false;
    }

    public void Eliminar(int dato)
    {
        Raiz = EliminarNodo(Raiz, dato);
    }

    private Nodo EliminarNodo(Nodo actual, int dato)
    {
        if (actual == null)
            return null;

        if (dato < actual.Dato)
            actual.Izquierdo = EliminarNodo(actual.Izquierdo, dato);
        else if (dato > actual.Dato)
            actual.Derecho = EliminarNodo(actual.Derecho, dato);
        else
        {
            if (actual.Izquierdo == null)
                return actual.Derecho;
            if (actual.Derecho == null)
                return actual.Izquierdo;

            Nodo sucesor = actual.Derecho;
            while (sucesor.Izquierdo != null)
                sucesor = sucesor.Izquierdo;

            actual.Dato = sucesor.Dato;
            actual.Derecho = EliminarNodo(actual.Derecho, sucesor.Dato);
        }
        return actual;
    }

    //Preorden
    public void Preorden(Nodo actual)
    {
        if (actual != null)
        {
            Console.Write(actual.Dato + " ");
            Preorden(actual.Izquierdo);
            Preorden(actual.Derecho);
        }
    }

    //Inorden
    public void Inorden(Nodo actual)
    {
        if (actual != null)
        {
            Inorden(actual.Izquierdo);
            Console.Write(actual.Dato + " ");
            Inorden(actual.Derecho);
        }
    }

    //Postorden
    public void Postorden(Nodo actual)
    {
        if (actual != null)
        {
            Postorden(actual.Izquierdo);
            Postorden(actual.Derecho);
            Console.Write(actual.Dato + " ");
        }
    }
}

class Program
{
    static void Main()
    {
        ArbolBinario arbol = new ArbolBinario();
        int opcion = -1;
        int numero;

        do
        {
            Console.WriteLine("\n====== Menú de Opciones ======");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Recorrido PreOrden");
            Console.WriteLine("5. Recorrido InOrden");
            Console.WriteLine("6. Recorrido PostOrden");
            Console.WriteLine("0. Salir");

            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Entrada inválida. Intente nuevamente.");
                opcion = -1;
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese un número para insertar: ");
                    if (int.TryParse(Console.ReadLine(), out numero))
                        arbol.Insertar(numero);
                    else
                        Console.WriteLine("Entrada inválida.");
                    break;

                case 2:
                    Console.Write("Ingrese un número para buscar: ");
                    if (int.TryParse(Console.ReadLine(), out numero))
                    {
                        bool encontrado = arbol.Buscar(numero);
                        Console.WriteLine(encontrado
                            ? "Número encontrado."
                            : "Número no encontrado.");
                    }
                    else
                    {
                        Console.WriteLine("Entrada inválida.");
                    }
                    break;

                case 3:
                    Console.Write("Ingrese un número para eliminar: ");
                    if (int.TryParse(Console.ReadLine(), out numero))
                        arbol.Eliminar(numero);
                    else
                        Console.WriteLine("Entrada inválida.");
                    break;

                case 4:
                    Console.WriteLine("Recorrido PreOrden:");
                    arbol.Preorden(arbol.Raiz);
                    Console.WriteLine();
                    break;

                case 5:
                    Console.WriteLine("Recorrido InOrden:");
                    arbol.Inorden(arbol.Raiz);
                    Console.WriteLine();
                    break;

                case 6:
                    Console.WriteLine("Recorrido PostOrden:");
                    arbol.Postorden(arbol.Raiz);
                    Console.WriteLine();
                    break;

                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida. Intente nuevamente.");
                    break;
            }

        } while (opcion != 0);
    }
}