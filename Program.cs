using System;
using System.Collections.Generic;
using System.Text;

namespace PilasYColas
{
    /// <summary>
    /// - Pila (Stack) para historial de navegación (PARTE I).
    /// - Cola (Queue) para atención de clientes en un banco (PARTE II).
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("======================================");
                Console.WriteLine("1. Historial de Navegación (Pila)");
                Console.WriteLine("2. Atención de Clientes en Banco (Cola)");
                Console.WriteLine("0. Salir");
                Console.WriteLine("======================================");
                Console.Write("Elige una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:
                        EjecutarNavegador();
                        break;
                    case 2:
                        EjecutarBanco();
                        break;
                    case 0:
                        Console.WriteLine("\nSaliendo del programa...");
                        Pausa();
                        break;
                    default:
                        Console.WriteLine("\nOpcion no valida. Intentalo de nuevo.");
                        Pausa();
                        break;
                }

            } while (opcion != 0);
        }

        /// <summary>
        /// Pausa estandar para que el usuario pueda leer la salida.
        /// </summary>
        static void Pausa()
        {
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // PARTE I – Pilas(Stacks)
        // Ejercicio 1: Historial de navegación
        /// Simula un navegador web usando una pila para el historial.

        static void EjecutarNavegador()
        {
            // Pila para guardar el historial de paginas visitadas.
            Stack<string> historial = new Stack<string>();

            // Pagina actual no esta dentro de la pila, la pila guarda el camino hacia atrás.
            string paginaActual = "Inicio";

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("====== Navegador Web (Pila) ======\n");
                Console.WriteLine($"Pagina actual: {paginaActual}");
                Console.WriteLine("\nOpciones:");
                Console.WriteLine("1. Visitar nueva pagina");
                Console.WriteLine("2. Volver a la pagina anterior");
                Console.WriteLine("3. Mostrar historial");
                Console.WriteLine("0. Volver al menu principal");
                Console.Write("\nElige una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:
                        // Visitar nueva pagina.
                        Console.Write("\nEscribe la URL o nombre de la nueva pagina: ");
                        string nuevaPagina = Console.ReadLine() ?? string.Empty;

                        // Antes de cambiar de página guardamos la actual en la pila.
                        historial.Push(paginaActual);

                        // Actualizamos la pagina actual.
                        paginaActual = nuevaPagina;

                        Console.WriteLine($"\nHas navegado a: {paginaActual}");
                        Pausa();
                        break;

                    case 2:
                        // Volver a la página anterior.
                        if (historial.Count > 0)
                        {
                            // Sacamos la pagina anterior de la pila y la ponemos como actual.
                            paginaActual = historial.Pop();
                            Console.WriteLine($"\nVolviste a: {paginaActual}");
                        }
                        else
                        {
                            Console.WriteLine("\nNo hay paginas anteriores en el historial.");
                        }
                        Pausa();
                        break;

                    case 3:
                        // Mostrar historial de navegación guardado en la pila.
                        Console.WriteLine("\nHistorial desde la mas reciente hacia atras:");
                        if (historial.Count == 0)
                        {
                            Console.WriteLine("El historial esta vacío.");
                        }
                        else
                        {
                            // Importante: iterar un Stack lo recorre desde el ultimo push.
                            foreach (string pagina in historial)
                            {
                                Console.WriteLine("- " + pagina);
                            }
                        }
                        Pausa();
                        break;

                    case 0:
                        // Volver al menú principal.
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida.");
                        Pausa();
                        break;
                }

            } while (opcion != 0);
        }

        // PARTE II – Colas(Queues)
        // Ejercicio 2: Atención de clientes en un banco
        /// Simula el sistema de atencion de un banco usando una Cola.

        static void EjecutarBanco()
        {
            // Cola de clientes esperando.
            Queue<string> colaClientes = new Queue<string>();

            // Cliente actualmente siendo atendido.
            string clienteEnAtencion = "(ninguno)";

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("====== Banco - Atención de Clientes (Cola) ======\n");

                Console.WriteLine($"Cliente en atención: {clienteEnAtencion}");
                Console.WriteLine("\nOpciones:");
                Console.WriteLine("1. Agregar cliente a la cola");
                Console.WriteLine("2. Atender siguiente cliente");
                Console.WriteLine("3. Mostrar clientes en espera");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("\nElige una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:
                        // Llegada de un nuevo cliente al banco.
                        Console.Write("\nNombre del cliente: ");
                        string nuevoCliente = Console.ReadLine() ?? string.Empty;

                        // Encolamos (enqueue) al nuevo cliente al final de la cola.
                        colaClientes.Enqueue(nuevoCliente);

                        Console.WriteLine($"\nEl cliente \"{nuevoCliente}\" ha sido agregado a la cola.");
                        Pausa();
                        break;

                    case 2:
                        // Atender al siguiente cliente (dequeue).
                        if (colaClientes.Count > 0)
                        {
                            // Sacamos el primero en la cola y lo ponemos como cliente en atención.
                            clienteEnAtencion = colaClientes.Dequeue();
                            Console.WriteLine($"\nAhora se está atendiendo al cliente: {clienteEnAtencion}");
                        }
                        else
                        {
                            Console.WriteLine("\nNo hay clientes en la cola para atender.");
                        }
                        Pausa();
                        break;

                    case 3:
                        // Mostrar todos los clientes que están esperando.
                        Console.WriteLine("\nClientes en espera:");

                        if (colaClientes.Count == 0)
                        {
                            Console.WriteLine("(No hay clientes esperando)");
                        }
                        else
                        {
                            int turno = 1;
                            foreach (string cliente in colaClientes)
                            {
                                Console.WriteLine($"{turno}. {cliente}");
                                turno++;
                            }
                        }
                        Pausa();
                        break;

                    case 0:
                        // Volver al menú principal.
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida.");
                        Pausa();
                        break;
                }

            } while (opcion != 0);
        }
    }
}
