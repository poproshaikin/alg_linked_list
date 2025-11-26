namespace AlgLinkedList;

public class LinkedList<T>
{
    public LinkedListNode<T>? First { get; private set; }
    public LinkedListNode<T>? Last { get; private set; }

    public bool IsEmpty => First == null;

    public void AddFirst(T value)
    {
        var newNode = new LinkedListNode<T>(value);

        if (IsEmpty)
        {
            First = Last = newNode;
        }
        else
        {
            newNode.Next = First;
            First!.Previous = newNode;
            First = newNode;
        }
    }

    public void AddLast(T value)
    {
        var newNode = new LinkedListNode<T>(value);

        if (IsEmpty)
        {
            First = Last = newNode;
        }
        else
        {
            Last!.Next = newNode;
            newNode.Previous = Last;
            Last = newNode;
        }
    }

    public T? RemoveFirst()
    {
        if (IsEmpty)
            return default;

        var value = First!.Value;

        First = First.Next;
        if (First != null)
            First.Previous = null;
        else
            Last = null; 

        return value;
    }

    public T? RemoveLast()
    {
        if (IsEmpty)
            return default;

        var value = Last!.Value;

        Last = Last.Previous;
        if (Last != null)
            Last.Next = null;
        else
            First = null; 

        return value;
    }

    public void AddAfter(LinkedListNode<T> node, T value)
    {
        ArgumentNullException.ThrowIfNull(node);

        var newNode = new LinkedListNode<T>(value)
        {
            Previous = node,
            Next = node.Next
        };

        if (node.Next != null)
            node.Next.Previous = newNode;
        else
            Last = newNode; 

        node.Next = newNode;
    }

    public void AddBefore(LinkedListNode<T> node, T value)
    {
        ArgumentNullException.ThrowIfNull(node);

        var newNode = new LinkedListNode<T>(value)
        {
            Next = node,
            Previous = node.Previous
        };

        if (node.Previous != null)
            node.Previous.Next = newNode;
        else
            First = newNode; 

        node.Previous = newNode;
    }
    
    public int Count
    {
        get
        {
            int count = 0;
            var current = First;
            while (current != null)
            {
                count++;
                current = current.Next;
            }
            return count;
        }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be non-negative.");

            var current = First;
            int currentIndex = 0;

            while (current != null)
            {
                if (currentIndex == index)
                    return current.Value;

                current = current.Next;
                currentIndex++;
            }

            throw new ArgumentOutOfRangeException(nameof(index), "Index exceeds the bounds of the linked list.");
        }
    }

    public void RemoveAt(int index)
    {
        if (index < 0)
            throw new ArgumentOutOfRangeException(nameof(index), "Index must be non-negative.");

        var current = First;
        int currentIndex = 0;

        while (current != null)
        {
            if (currentIndex == index)
            {
                if (current.Previous != null)
                    current.Previous.Next = current.Next;
                else
                    First = current.Next; 

                if (current.Next != null)
                    current.Next.Previous = current.Previous;
                else
                    Last = current.Previous; 

                return;
            }

            current = current.Next;
            currentIndex++;
        }

        throw new ArgumentOutOfRangeException(nameof(index), "Index exceeds the bounds of the linked list.");
    }
}