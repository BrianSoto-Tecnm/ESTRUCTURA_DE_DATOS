// ==================================================================
// EXAMEN UNIDAD 3 - OPCION A: BANCO
// Cola FIFO para clientes ordinarios y cola de prioridad para
// clientes preferentes. Operaciones: agregar, atender y mostrar.
// ==================================================================
using System;

namespace Examen_Banco
{
    public class Cliente
    {
        public int Turno { get; set; }
        public string Nombre { get; set; }
        public int Prioridad { get; set; } // 0 = ordinario, 1 = alta, 2 = media, 3 = baja

        public Cliente(int turno, string nombre, int prioridad)
        {
            Turno = turno;
            Nombre = nombre;
            Prioridad = prioridad;
        }

        public override string ToString()
        {
            return Prioridad == 0
                ? $"Turno {Turno:000} | {Nombre} | Ordinario"
                : $"Turno {Turno:000} | {Nombre} | Preferente (prioridad {Prioridad})";
        }
    }

    public class Nodo
    {
        public Cliente Datos { get; set; }
        public Nodo? Siguiente { get; set; }

        public Nodo(Cliente cliente)
        {
            Datos = cliente;
            Siguiente = null;
        }
    }

    // Cola FIFO: el primero en llegar es el primero en salir.
    public class ColaNormal
    {
        private Nodo? frente;
        private Nodo? final;

        public bool Vacia() => frente == null;

        public void Encolar(Cliente cliente)
        {
            Nodo nuevo = new Nodo(cliente);

            if (frente == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                final!.Siguiente = nuevo;
                final = nuevo;
            }
        }

        public Cliente? Desencolar()
        {
            if (frente == null) return null;

            Cliente cliente = frente.Datos;
            frente = frente.Siguiente;

            if (frente == null) final = null;
            return cliente;
        }

        public void Mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("  (sin clientes ordinarios)");
                return;
            }

            Nodo? actual = frente;
            while (actual != null)
            {
                Console.WriteLine("  " + actual.Datos);
                actual = actual.Siguiente;
            }
        }
    }

    // Cola de prioridad: se inserta ordenada (1 alta, 2 media, 3 baja).
    // Si hay empate, se respeta el orden de llegada.
    public class ColaPrioridad
    {
        private Nodo? frente;

        public bool Vacia() => frente == null;

        public void Encolar(Cliente cliente)
        {
            Nodo nuevo = new Nodo(cliente);

            if (frente == null || cliente.Prioridad < frente.Datos.Prioridad)
            {
                nuevo.Siguiente = frente;
                frente = nuevo;
                return;
            }

            Nodo actual = frente;

            while (actual.Siguiente != null &&
                   actual.Siguiente.Datos.Prioridad <= cliente.Prioridad)
            {
                actual = actual.Siguiente;
            }

            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        public Cliente? Desencolar()
        {
            if (frente == null) return null;

            Cliente cliente = frente.Datos;
            frente = frente.Siguiente;
            return cliente;
        }

        public void Mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("  (sin clientes preferentes)");
                return;
            }

            Nodo? actual = frente;
            while (actual != null)
            {
                Console.WriteLine("  " + actual.Datos);
                actual = actual.Siguiente;
            }
        }
    }

    internal class Program
    {
        static readonly ColaNormal ordinarios = new ColaNormal();
        static readonly ColaPrioridad preferentes = new ColaPrioridad();
        static int turno = 0;
        static int pendientes = 0;

        static void Main()
        {
            int opcion;

            do
            {
                try { Console.Clear(); } catch { }

                Console.WriteLine("===== BANCO =====");
                Console.WriteLine($"Clientes pendientes: {pendientes}");
                Console.WriteLine("1. Agregar cliente ordinario");
                Console.WriteLine("2. Agregar cliente preferente");
                Console.WriteLine("3. Atender siguiente");
                Console.WriteLine("4. Mostrar pendientes");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");

                opcion = LeerEntero();

                switch (opcion)
                {
                    case 1:
                        Agregar(false);
                        break;

                    case 2:
                        Agregar(true);
                        break;

                    case 3:
                        AtenderSiguiente();
                        break;

                    case 4:
                        MostrarPendientes();
                        break;

                    case 0:
                        Console.WriteLine("Fin del programa.");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida.");
                        Pausar();
                        break;
                }

            } while (opcion != 0);
        }

        static void Agregar(bool preferente)
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.Write("El nombre no puede estar vacio. Nombre: ");
                nombre = Console.ReadLine() ?? "";
            }

            int prioridad = preferente ? LeerPrioridad() : 0;

            turno++;
            Cliente cliente = new Cliente(turno, nombre.Trim(), prioridad);

            if (preferente)
                preferentes.Encolar(cliente);
            else
                ordinarios.Encolar(cliente);

            pendientes++;
            Console.WriteLine("Agregado: " + cliente);
            Pausar();
        }

        static void AtenderSiguiente()
        {
            // Primero se atienden los preferentes; si no hay, los ordinarios.
            Cliente? cliente = !preferentes.Vacia()
                ? preferentes.Desencolar()
                : ordinarios.Desencolar();

            if (cliente == null)
            {
                Console.WriteLine("No hay clientes pendientes.");
            }
            else
            {
                pendientes--;
                Console.WriteLine("Atendiendo: " + cliente);
            }

            Pausar();
        }

        static void MostrarPendientes()
        {
            Console.WriteLine("--- PREFERENTES (se atienden primero) ---");
            preferentes.Mostrar();

            Console.WriteLine("--- ORDINARIOS (FIFO) ---");
            ordinarios.Mostrar();

            Console.WriteLine($"Total pendientes: {pendientes}");
            Pausar();
        }

        static int LeerPrioridad()
        {
            int prioridad;

            do
            {
                Console.Write("Prioridad (1 alta, 2 media, 3 baja): ");
            }
            while (!int.TryParse(Console.ReadLine(), out prioridad) ||
                   prioridad < 1 || prioridad > 3);

            return prioridad;
        }

        static int LeerEntero()
        {
            int numero;

            while (!int.TryParse(Console.ReadLine(), out numero))
                Console.Write("Numero invalido. Intente de nuevo: ");

            return numero;
        }

        static void Pausar()
        {
            try { Console.ReadKey(); } catch { }
        }
    }
}
