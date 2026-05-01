using System;
using System.Collections.Generic;

namespace Workshop5_LinkedLists
{
    
    public class DoublyLinkedList<T> where T : IComparable<T>
    {
        // ── Internal state ────────────────────────────────────────────
        private DoubleNode<T>? head;   // First node
        private DoubleNode<T>? tail;   // Last node

        public DoublyLinkedList()
        {
            head = null;
            tail = null;
        }

        /// <summary>Returns true when the list has no elements.</summary>
        public bool IsEmpty() => head == null;

       
        // 1.Insert keeping ascending order
        
        public void InsertAscending(T data)
        {
            DoubleNode<T> newNode = new DoubleNode<T>(data);

            // ── Case A: list is empty 
            if (head == null)
            {
                head = tail = newNode;
                return;
            }

            // ── Find the first node strictly GREATER than the new data ─
            DoubleNode<T>? current = head;
            while (current != null && current.Data.CompareTo(data) <= 0)
                current = current.Next;

            // ── Case B: new data is the largest → insert at the end ───
            if (current == null)
            {
                tail!.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
            // ── Case C: new data is the smallest → insert at the head ─
            else if (current.Prev == null)
            {
                newNode.Next = head;
                head!.Prev = newNode;
                head = newNode;
            }
            // ── Case D: insert between current.Prev and current ───────
            else
            {
                newNode.Prev = current.Prev;
                newNode.Next = current;
                current.Prev!.Next = newNode;
                current.Prev = newNode;
            }
        }

        // ══════════════════════════════════════════════════════════════
        // 2.head → tail
        // ══════════════════════════════════════════════════════════════
        /// <summary>Prints the list from the first element to the last.</summary>
        public void PrintForward()
        {
            if (IsEmpty()) { Console.WriteLine("  [Lista vacía]"); return; }

            Console.Write("  null <-> ");
            DoubleNode<T>? current = head;
            while (current != null)
            {
                Console.Write(current.Data);
                Console.Write(current.Next != null ? " <-> " : " <-> null\n");
                current = current.Next;
            }
        }

        // ══════════════════════════════════════════════════════════════
        // 3.tail → head
        // ══════════════════════════════════════════════════════════════
        /// <summary>Prints the list from the last element to the first.</summary>
        public void PrintBackward()
        {
            if (IsEmpty()) { Console.WriteLine("  [Lista vacía]"); return; }

            Console.Write("  null <-> ");
            DoubleNode<T>? current = tail;
            while (current != null)
            {
                Console.Write(current.Data);
                Console.Write(current.Prev != null ? " <-> " : " <-> null\n");
                current = current.Prev;
            }
        }

        // ══════════════════════════════════════════════════════════════
        // 4.reverse in-place
        // ══════════════════════════════════════════════════════════════
        /// <summary>
        /// Reverses the list so it goes from largest to smallest.
        /// Swaps every node's Next and Prev pointers, then swaps head ↔ tail.
        /// O(n).
        /// </summary>
        public void SortDescending()
        {
            if (IsEmpty()) { Console.WriteLine("  [Lista vacía]"); return; }

            DoubleNode<T>? current = head;
            DoubleNode<T>? temp = null;

            // Swap Next and Prev on every node
            while (current != null)
            {
                temp = current.Prev;
                current.Prev = current.Next;
                current.Next = temp;
                current = current.Prev;   // advance (was .Next before swap)
            }

            // The old head is now the tail, and vice-versa
            temp = head;
            head = tail;
            tail = temp;
        }

        // ══════════════════════════════════════════════════════════════
        // 5.
        // ══════════════════════════════════════════════════════════════
        /// <summary>
        /// Calculates and prints the mode(s) – the most-frequent value(s).
        /// If several values share the same max frequency, all are printed.
        /// </summary>
        public void ShowMode()
        {
            if (IsEmpty()) { Console.WriteLine("  [Lista vacía]"); return; }

            Dictionary<T, int> freq = GetFrequencies();

            // Find maximum frequency
            int maxFreq = 0;
            foreach (var kv in freq)
                if (kv.Value > maxFreq) maxFreq = kv.Value;

            // Collect every value that reaches that maximum
            var modes = new List<T>();
            foreach (var kv in freq)
                if (kv.Value == maxFreq) modes.Add(kv.Key);

            if (modes.Count == 1)
                Console.WriteLine($"  Moda: {modes[0]}  (aparece {maxFreq} veces)");
            else
            {
                Console.Write("  Modas: ");
                Console.WriteLine(string.Join(", ", modes));
                Console.WriteLine($"  Cada una aparece {maxFreq} veces");
            }
        }

        // ══════════════════════════════════════════════════════════════
        // 6.asterisk bar chart
        // ══════════════════════════════════════════════════════════════
        /// <summary>
        /// Prints a horizontal bar chart where each bar length equals
        /// the number of times that element appears in the list.
        /// </summary>
        public void ShowGraphic()
        {
            if (IsEmpty()) { Console.WriteLine("  [Lista vacía]"); return; }

            Dictionary<T, int> freq = GetFrequencies();

            Console.WriteLine("  Gráfico de ocurrencias:");
            Console.WriteLine("  " + new string('─', 35));
            foreach (var kv in freq)
            {
                string bar = new string('*', kv.Value);
                // Left-align the key in a 12-char column for neat formatting
                Console.WriteLine($"  {kv.Key,-12} {bar}  ({kv.Value})");
            }
            Console.WriteLine("  " + new string('─', 35));
        }

        // ══════════════════════════════════════════════════════════════
        // 7. 
        // ══════════════════════════════════════════════════════════════
        /// <summary>
        /// Returns true if <paramref name="data"/> appears at least once in the list.
        /// Sequential search, O(n).
        /// </summary>
        public bool Exists(T data)
        {
            DoubleNode<T>? current = head;
            while (current != null)
            {
                if (current.Data!.Equals(data)) return true;
                current = current.Next;
            }
            return false;
        }

        // ══════════════════════════════════════════════════════════════
        // 8. removes the first match
        // ══════════════════════════════════════════════════════════════
        /// <summary>
        /// Finds and removes the FIRST node that contains <paramref name="data"/>.
        /// O(n).
        /// </summary>
        public void RemoveOne(T data)
        {
            DoubleNode<T>? current = head;
            while (current != null)
            {
                if (current.Data!.Equals(data))
                {
                    Unlink(current);
                    Console.WriteLine($"  ✔ Una ocurrencia de '{data}' eliminada.");
                    return;
                }
                current = current.Next;
            }
            Console.WriteLine($"  ✘ '{data}' no se encontró en la lista.");
        }

        // ══════════════════════════════════════════════════════════════
        // 9. Delete
        // ══════════════════════════════════════════════════════════════
        /// <summary>
        /// Removes EVERY node that contains <paramref name="data"/>.
        /// Saves the next pointer before unlinking so the traversal continues safely.
        /// O(n).
        /// </summary>
        public void RemoveAll(T data)
        {
            int count = 0;
            DoubleNode<T>? current = head;

            while (current != null)
            {
                DoubleNode<T>? next = current.Next;   // save before possible removal
                if (current.Data!.Equals(data))
                {
                    Unlink(current);
                    count++;
                }
                current = next;
            }

            if (count > 0)
                Console.WriteLine($"  ✔ {count} ocurrencia(s) de '{data}' eliminadas.");
            else
                Console.WriteLine($"  ✘ '{data}' no se encontró en la lista.");
        }

        // ══════════════════════════════════════════════════════════════
        // PRIVATE HELPERS
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// Detaches <paramref name="node"/> from the list by updating its
        /// neighbours' pointers and adjusting head/tail if needed.
        /// </summary>
        private void Unlink(DoubleNode<T> node)
        {
            // Patch the previous node (or update head)
            if (node.Prev != null)
                node.Prev.Next = node.Next;
            else
                head = node.Next;

            // Patch the next node (or update tail)
            if (node.Next != null)
                node.Next.Prev = node.Prev;
            else
                tail = node.Prev;
        }

        /// <summary>
        /// Traverses the list once and returns a dictionary mapping
        /// each distinct value to how many times it appears.
        /// Order of keys reflects the current list order.
        /// </summary>
        private Dictionary<T, int> GetFrequencies()
        {
            var freq = new Dictionary<T, int>();
            DoubleNode<T>? current = head;
            while (current != null)
            {
                if (freq.ContainsKey(current.Data!))
                    freq[current.Data!]++;
                else
                    freq[current.Data!] = 1;
                current = current.Next;
            }
            return freq;
        }
    }
}