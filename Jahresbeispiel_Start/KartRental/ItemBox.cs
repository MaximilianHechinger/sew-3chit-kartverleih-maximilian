namespace KartRental;

// Step 4: a box holds at most Capacity things of type T. Take gives back the one put in last.
// Capacity 0 or less: ArgumentException. Put into a full box, Take from an empty box:
// InvalidOperationException.
public class ItemBox<T>
{
    // Step 4: where do the things go? One field is enough.

    public int Capacity { get; }

    public ItemBox(int capacity)
    {
        throw new NotImplementedException(); // Step 4
    }

    public int Count => throw new NotImplementedException(); // Step 4

    public bool IsFull => throw new NotImplementedException(); // Step 4

    public void Put(T item)
    {
        throw new NotImplementedException(); // Step 4
    }

    public T Take()
    {
        throw new NotImplementedException(); // Step 4
    }
}
