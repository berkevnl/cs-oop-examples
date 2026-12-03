namespace InterfaceApp;

// Karşılaştırma arayüzü
public interface IMyComparable<T>
{
    int CompareTo(T other);
}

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