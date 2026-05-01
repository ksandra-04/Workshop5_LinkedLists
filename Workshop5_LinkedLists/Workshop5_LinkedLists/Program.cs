using System;

namespace Workshop5_LinkedLists
{
    /// <summary>
    /// Entry point. Shows a menu-driven console app that exercises every
    /// operation required by Taller #5 – Listas Ligadas.
    ///
    /// Change <string> to <int> or <double> on the list declaration below
    /// if you want to work with numbers instead of text.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // ── Create the doubly linked list ─────────────────────────
            // Swap <string> for <int> or <double> to use numeric data.
            var list = new DoublyLinkedList<string>();

            int option;

            do
            {
                PrintMenu();
                Console.Write("  Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out option))
                {
                    Warn("Opción inválida, ingrese un número del 0 al 9.");
                    continue;
                }

                Console.WriteLine();

                switch (option)
                {
                    // ── 1. Adicionar ──────────────────────────────────
                    case 1:
                        Console.Write("  Dato a agregar: ");
                        string? input = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(input))
                        {
                            Warn("No se ingresó ningún dato.");
                            break;
                        }
                        list.InsertAscending(input.Trim());
                        Console.WriteLine($"  ✔ '{input.Trim()}' agregado en orden ascendente.");
                        break;

                    // ── 2. Mostrar hacia adelante ─────────────────────
                    case 2:
                        Console.WriteLine("  ► Lista (adelante):");
                        list.PrintForward();
                        break;

                    // ── 3. Mostrar hacia atrás ────────────────────────
                    case 3:
                        Console.WriteLine("  ◄ Lista (atrás):");
                        list.PrintBackward();
                        break;

                    // ── 4. Ordenar descendentemente ───────────────────
                    case 4:
                        list.SortDescending();
                        Console.WriteLine("  Lista reordenada de mayor a menor:");
                        list.PrintForward();
                        break;

                    // ── 5. Mostrar moda(s) ────────────────────────────
                    case 5:
                        list.ShowMode();
                        break;

                    // ── 6. Mostrar gráfico ────────────────────────────
                    case 6:
                        list.ShowGraphic();
                        break;

                    // ── 7. Existe ─────────────────────────────────────
                    case 7:
                        Console.Write("  Dato a buscar: ");
                        string? search = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(search)) { Warn("Dato vacío."); break; }
                        bool found = list.Exists(search.Trim());
                        Console.WriteLine(found
                            ? $"  ✔ '{search.Trim()}' existe en la lista."
                            : $"  ✘ '{search.Trim()}' NO existe en la lista.");
                        break;

                    // ── 8. Eliminar una ocurrencia ────────────────────
                    case 8:
                        Console.Write("  Dato a eliminar (primera ocurrencia): ");
                        string? removeOne = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(removeOne)) { Warn("Dato vacío."); break; }
                        list.RemoveOne(removeOne.Trim());
                        break;

                    // ── 9. Eliminar todas las ocurrencias ─────────────
                    case 9:
                        Console.Write("  Dato a eliminar (todas las ocurrencias): ");
                        string? removeAll = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(removeAll)) { Warn("Dato vacío."); break; }
                        list.RemoveAll(removeAll.Trim());
                        break;

                    // ── 0. Salir ──────────────────────────────────────
                    case 0:
                        Console.WriteLine("  ¡Hasta luego!");
                        break;

                    default:
                        Warn("Opción fuera de rango (0–9).");
                        break;
                }

                if (option != 0)
                {
                    Console.WriteLine();
                    Console.Write("  Presione ENTER para continuar...");
                    Console.ReadLine();
                }

            } while (option != 0);
        }

        static void PrintMenu()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  +-------------------------------------------+");
            Console.WriteLine("  |    Workshop5_LinkedLists#5");
            Console.WriteLine("  +-------------------------------------------+");
            Console.WriteLine("  |  1. Adicionar                             |");
            Console.WriteLine("  |  2. Mostrar hacia adelante                |");
            Console.WriteLine("  |  3. Mostrar hacia atras                   |");
            Console.WriteLine("  |  4. Ordenar descendentemente              |");
            Console.WriteLine("  |  5. Mostrar la(s) moda(s)                 |");
            Console.WriteLine("  |  6. Mostrar grafico                       |");
            Console.WriteLine("  |  7. Existe                                |");
            Console.WriteLine("  |  8. Eliminar una ocurrencia               |");
            Console.WriteLine("  |  9. Eliminar todas las ocurrencias        |");
            Console.WriteLine("  |  0. Salir                                 |");
            Console.WriteLine("  +-------------------------------------------+");
            Console.WriteLine();
        }

        static void Warn(string msg) =>
            Console.WriteLine($"  [!] {msg}");
    }
}