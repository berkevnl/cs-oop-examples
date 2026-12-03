namespace InterfaceApp;

// Dolaşma arayüzü
public interface IMyEnumerator<T>
{
    T Current { get; }
    bool MoveNext();
    void Reset();
}

// Gezilebilir koleksiyon arayüzü
public interface IMyEnumerable<T>
{
    IMyEnumerator<T> GetEnumerator();
}
