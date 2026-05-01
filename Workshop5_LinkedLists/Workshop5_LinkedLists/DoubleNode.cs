namespace Workshop5_LinkedLists
{
    /// <summary>
    /// Represents a single node in a doubly linked list.
    /// Each node holds a piece of data and references to both
    /// the next and previous nodes in the chain.
    /// </summary>
    /// <typeparam name="T">Type of data stored (must be comparable).</typeparam>
    public class DoubleNode<T>
    {
        /// <summary>The value stored in this node.</summary>
        public T Data { get; set; }

        /// <summary>Pointer to the next node (null if last).</summary>
        public DoubleNode<T>? Next { get; set; }

        /// <summary>Pointer to the previous node (null if first).</summary>
        public DoubleNode<T>? Prev { get; set; }

        /// <summary>Creates a node with the given data and null links.</summary>
        public DoubleNode(T data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }
}