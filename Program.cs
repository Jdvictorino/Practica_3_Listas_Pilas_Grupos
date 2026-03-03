using System;
using System.Collections.Generic;
using System.Threading;


namespace Practica_3
{
    class Program
    {
        /*====================================================================
         * PUNTO DE ENTRADA: Main
         * - Muestra el menú principal y controla el flujo del programa.
         =====================================================================*/
        // Listas para estudiantes y calificaciones
        static List<string> estudiantes = new List<string>
        {
        "Juan Victorino",
        "María Pérez",
        "Carlos Gómez",
        "Ana Martínez",
        "Luis Rodríguez"
        };
        // Lista de calificaciones correspondiente a cada estudiante
        static List<int> calificaciones = new List<int>
        {
        99, 90, 86, 75, 89
        };

        // Cola para atención al cliente
        static Queue<string> clientesEnEspera = new Queue<string>();

        // Pila para tareas
        static Stack<string> pilaDeTareas = new Stack<string>();


        /*====================================================================
         * PUNTO DE ENTRADA: Main
         * - Muestra el menú principal y controla el flujo del programa.
         =====================================================================*/
        static void Main(string[] args)
        {
            // Configuración inicial de la consola
            Console.Title = "System Vision - Estructuras de Datos (Listas, Pilas y Colas";

            // Mostrar pantalla de bienvenida
            MostrarBienvenida();
            Thread.Sleep(3000);
            Console.Clear();

            // Mostrar menú principal
            MenuPrincipal();
        }

        /*====================================================================
         * 
         
         =====================================================================*/
        static void MostrarBienvenida()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
       __________________________________________________________
      /                                                          \
     |    _   _   _   _   _   _   _   _   _   _   _   _   _   _   |
     |   / \ / \ / \ / \ / \ / \ / \ / \ / \ / \ / \ / \ / \ / \  |
     |  ( S | Y | S | T | E | M |   | V | I | S | I | O | N | | ) |
     |   \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/  |
      \__________________________________________________________/
         ");
            Console.ForegroundColor = ConsoleColor.White;

            // Información de la aplicación
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("     ===========================================================");
            Console.WriteLine($"       Bienvenido a System Vision, by Jdvictorino Dev.");
            Console.WriteLine($"       Practica 3: Listas, Pilas y Grupos");
            Console.WriteLine($"       Usuario: {Environment.UserName}");
            Console.WriteLine($"       Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"       Creado por Juan Victorino - Matrícula: 20220900");
            Console.WriteLine("     ===========================================================\n");
            Console.ForegroundColor = ConsoleColor.White;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n      [Cargando.... Espere...]");
            Console.ForegroundColor = ConsoleColor.White;
        }

        /*====================================================================
         * MENÚ PRINCIPAL:
         * - Permite navegar entre los diferentes ejercicios.
         * - Cada opción demuestra un concepto de POO.
         =====================================================================*/
        static void MenuPrincipal()
        {
            int opcion = 0;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
      __________________________________________________________
     /                                                          \
    |    _   _   _   _   _   _   _   _   _   _   _   _   _   _   |
    |   / \ / \ / \ / \ / \ / \ / \ / \ / \ / \ / \ / \ / \ / \  |
    |  ( S | Y | S | T | E | M |   | V | I | S | I | O | N ) | | |
    |   \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/ \_/  |
     \__________________________________________________________/
        ");
            Console.ForegroundColor = ConsoleColor.White;
            // Mostrar opciones del menú
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("     ===========================================================");
            Console.WriteLine("                         MENÚ PRINCIPAL                         ");
            Console.WriteLine("     ===========================================================");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("      Opción 1: Consultar Lista de Estudiantes");
            Console.WriteLine("      Opción 2: Cola de Antención al Clientes (FIFO)");
            Console.WriteLine("      Opción 3: Pila de Tareas (LIFO)");
            Console.WriteLine("      Opción 4: Salir del Programa");
            Console.WriteLine("     ===========================================================");

            // Validar entrada del usuario
            while (opcion < 1 || opcion > 4)
            {
                Console.Write("\n      Ingrese su opción (1-4): ");
                string input = Console.ReadLine() ?? "";
                if (!int.TryParse(input, out opcion) || opcion < 1 || opcion > 4)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("      Esta opción no es válida. Intente de con otra.");
                    Console.ForegroundColor = ConsoleColor.White;
                    opcion = 0;
                }
            }

            switch (opcion)
            {
                case 1: // Mostrar lista de estudiantes
                    Console.Clear();
                    ListaDeEstudiantes();
                    break;
                case 2:// Mostrar cola de atención al cliente
                    Console.Clear();
                    ColaDeAntencionClientes();
                    break;
                case 3:// Mostrar pila de tareas
                    Console.Clear();
                    PilaDeTareas();
                    break;
                case 4: // Salir del programa
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n      ¡Hasta luego! Gracias por usar System Vision. ¡Hasta luego, {Environment.UserName}!");
                    Console.ForegroundColor = ConsoleColor.White;
                    Environment.Exit(0);
                    break;
            }

            // Volver al menú
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n      Presiona Enter para volver al menú principal...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.ReadLine();
            Console.Clear();
            MenuPrincipal();
        }

        /*====================================================================
         * FUNCION PARA LISTAR ESTUDIANTTES:
         * - Muestra la lista de estudiantes registrados.
         * - Permite realizar operaciones sobre la lista.
         * - Permite agregar, eliminar y buscar estudiantes.
         =====================================================================*/
        static void ListaDeEstudiantes()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("     ===========================================================");
                Console.WriteLine("                     LISTA DE ESTUDIANTES                      ");
                Console.WriteLine("     ===========================================================");
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine("\n      Estudiantes Registrados:\n");
                // Mostrar estudiantes con sus calificaciones
                for (int i = 0; i < estudiantes.Count; i++)
                {
                    Console.WriteLine($"       - {estudiantes[i]}  |  Calificación: {calificaciones[i]}");
                }

                Console.WriteLine("\n      Opciones:");
                Console.WriteLine("      1. Agregar Estudiante");
                Console.WriteLine("      2. Eliminar Estudiante");
                Console.WriteLine("      3. Buscar Estudiante");
                Console.WriteLine("      4. Volver al Menú Principal");
                Console.Write("\n      Seleccione una opción: ");
                string respuesta = Console.ReadLine();

                switch (respuesta)
                {
                    case "1": // Agregar nuevo estudiante
                        Console.Write("\n      Ingrese el nombre del nuevo estudiante: ");
                        string nuevo = Console.ReadLine();
                        Console.Write("      Ingrese la calificación del estudiante: ");
                        if (int.TryParse(Console.ReadLine(), out int calificacion))
                        {
                            estudiantes.Add(nuevo);
                            calificaciones.Add(calificacion);
                            Console.WriteLine($"\n      Estudiante '{nuevo}' agregado con calificación {calificacion}.");
                        }
                        else
                        {
                            Console.WriteLine("      Calificación inválida. No se agregó el estudiante.");
                        }
                        break;

                    case "2": // Eliminar estudiante por nombre
                        Console.Write("\n      Ingrese el nombre del estudiante a eliminar: ");
                        string eliminar = Console.ReadLine();

                        //Busca el indice del estudiante a eliminar dentro de la lista
                        int index = estudiantes.IndexOf(eliminar);
                        if (index != -1)
                        {
                            //elimina el estudiante y su calificación que tenagn el mismo numero de indice o posision dentro de llas listas
                            estudiantes.RemoveAt(index);
                            calificaciones.RemoveAt(index);
                            Console.WriteLine($"      Estudiante '{eliminar}' eliminado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine($"      Estudiante '{eliminar}' no existe o el nombre esta erroneo, favor verificar.");
                        }
                        break;

                    case "3": // Buscar estudiante por nombre
                        Console.Write("\n      Ingrese el nombre del estudiante a buscar: ");
                        string buscar = Console.ReadLine();
                        int idx = estudiantes.IndexOf(buscar);
                        if (idx != -1)
                        {
                            Console.WriteLine($"      Estudiante '{buscar}' encontrado con calificación {calificaciones[idx]}.");
                        }
                        else
                        {
                            Console.WriteLine($"      Estudiante '{buscar}' no existe o el nombre esta erroneo, favor verificar.");
                        }
                        break;

                    case "4": // Volver al menú principal
                        Console.Clear();
                        MenuPrincipal();
                        return;

                    default:
                        Console.WriteLine("      Opción no válida. Intente nuevamente.");
                        break;
                }

                Console.WriteLine("\n      Presione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
        /*====================================================================
         * FUNCIÓN PARA COLA DE ATENCIÓN AL CLIENTE:
         * - Muestra la lista de clientes en espera.
         * - Permite atender, agregar y volver al menú.
         =====================================================================*/
        static void ColaDeAntencionClientes()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("     ===========================================================");
            Console.WriteLine("                     COLA DE ATENCIÓN AL CLIENTE                ");
            Console.WriteLine("     ===========================================================");
            Console.ForegroundColor = ConsoleColor.White;

            // Inicializar clientes solo una vez
            if (clientesEnEspera.Count == 0)
            {
                clientesEnEspera.Enqueue("Cliente 1: Juan Pérez");
                clientesEnEspera.Enqueue("Cliente 2: María Gómez");
                clientesEnEspera.Enqueue("Cliente 3: Carlos Rodríguez");
                clientesEnEspera.Enqueue("Cliente 4: Ana Martínez");
                clientesEnEspera.Enqueue("Cliente 5: Luis Fernández");
                clientesEnEspera.Enqueue("Cliente 6: Sofía López");
                clientesEnEspera.Enqueue("Cliente 7: Pedro Sánchez");
                clientesEnEspera.Enqueue("Cliente 8: Laura García");
            }

            // Bucle de interacción con el usuario
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("     ===========================================================");
                Console.WriteLine("                     COLA DE ATENCIÓN AL CLIENTE                ");
                Console.WriteLine("     ===========================================================");
                Console.ForegroundColor = ConsoleColor.White;

                if (clientesEnEspera.Count == 0)
                {
                    Console.WriteLine("\n      No hay clientes en espera.");
                }
                else
                {
                    Console.WriteLine("\n      Estado actual de la cola:\n");
                    bool primero = true;
                    foreach (var cliente in clientesEnEspera)
                    {
                        if (primero)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"      Atendiendo → {cliente}");
                            Console.ForegroundColor = ConsoleColor.White;
                            primero = false;
                        }
                        else
                        {
                            Console.WriteLine($"       - {cliente} (En espera)");
                        }
                    }
                }

                // Menú de opciones
                Console.WriteLine("\n      OPCIONES:");
                Console.WriteLine("      1. Llamar siguiente cliente");
                Console.WriteLine("      2. Agregar nuevo cliente");
                Console.WriteLine("      3. Volver al Menú Principal");
                Console.Write("\n      Seleccione una opción: ");
                string respuesta = Console.ReadLine();

                switch (respuesta)
                {
                    case "1": // Atender siguiente cliente
                        if (clientesEnEspera.Count > 0)
                        {
                            string clienteActual = clientesEnEspera.Dequeue();
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\n      Cliente Actual: {clienteActual}");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            //muestra el siguiente cliente en espera
                            Console.WriteLine($"\n      Siguiente cliente en espera: "+(clientesEnEspera.Count > 0 ? clientesEnEspera.Peek() : "No hay más clientes en espera"));
                            Console.ForegroundColor = ConsoleColor.White;
                            
                        }
                        else
                        {
                            Console.WriteLine("\n      No hay clientes en espera.");
                        }
                        break;

                    case "2": // Agregar nuevo cliente
                        Console.Write("\n      Ingrese el nombre del nuevo cliente: ");
                        string nuevoCliente = Console.ReadLine();
                        clientesEnEspera.Enqueue($"Cliente {clientesEnEspera.Count + 1}: {nuevoCliente}");
                        Console.WriteLine($"\n      Cliente '{nuevoCliente}' agregado a la cola.");
                        break;

                    case "3": // Volver al menú principal
                        Console.Clear();
                        MenuPrincipal();
                        return;

                    default:
                        Console.WriteLine("      Opción no válida. Intente nuevamente.");
                        break;
                }

                Console.WriteLine("\n      Presione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        /*====================================================================
        * FUNCION PARA LISTAR ESTUDIANTTES:
        * - Muestra la lista de estudiantes registrados.
        * - Permite realizar operaciones sobre la lista.
        * - Permite agregar, eliminar y buscar estudiantes.
        =====================================================================*/

        static void PilaDeTareas()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("     ===========================================================");
            Console.WriteLine("                     PILA DE TAREAS (LIFO)                      ");
            Console.WriteLine("     ===========================================================");
            Console.ForegroundColor = ConsoleColor.White;

            // Inicializa la pila solo una vez
            if (pilaDeTareas.Count == 0)
            {
                pilaDeTareas.Push("Tarea 1: Revisar correos");
                pilaDeTareas.Push("Tarea 2: Preparar informe");
                pilaDeTareas.Push("Tarea 3: Reunión con el equipo");
                pilaDeTareas.Push("Tarea 4: Actualizar proyecto");
                pilaDeTareas.Push("Tarea 5: Llamar a cliente");
            }

            // Bucle principal del menú de tareas
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("     ===========================================================");
                Console.WriteLine("                     PILA DE TAREAS (LIFO)                      ");
                Console.WriteLine("     ===========================================================");
                Console.ForegroundColor = ConsoleColor.White;

                if (pilaDeTareas.Count == 0)
                {
                    Console.WriteLine("\n      No hay tareas pendientes.");
                }
                else
                {
                    Console.WriteLine("\n      Tareas en la pila (última en entrar = primera en salir):\n");
                    bool primera = true;
                    foreach (var tarea in pilaDeTareas)
                    {
                        if (primera)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"      Próxima tarea → {tarea}");
                            Console.ForegroundColor = ConsoleColor.White;
                            primera = false;
                        }
                        else
                        {
                            Console.WriteLine($"       - {tarea}");
                        }
                    }
                }

                Console.WriteLine("\n      OPCIONES:");
                Console.WriteLine("      1. Agregar nueva tarea");
                Console.WriteLine("      2. Completar (eliminar) tarea superior");
                Console.WriteLine("      3. Volver al Menú Principal");
                Console.Write("\n      Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": // Agregar tarea
                        Console.Write("\n      Ingrese la descripción de la nueva tarea: ");
                        string nuevaTarea = Console.ReadLine();
                        pilaDeTareas.Push($"Tarea {pilaDeTareas.Count + 1}: {nuevaTarea}");
                        Console.WriteLine($"\n      Tarea '{nuevaTarea}' agregada correctamente.");
                        break;

                    case "2": // Eliminar tarea superior
                        if (pilaDeTareas.Count > 0)
                        {
                            string tareaCompletada = pilaDeTareas.Pop();
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\n      Tarea completada y eliminada: {tareaCompletada}");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        else
                        {
                            Console.WriteLine("\n      No hay tareas para eliminar.");
                        }
                        break;

                    case "3": // Volver al menú principal
                        Console.Clear();
                        MenuPrincipal();
                        return;

                    default:
                        Console.WriteLine("\n      Opción no válida. Intente nuevamente.");
                        break;
                }

                Console.WriteLine("\n      Presione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}