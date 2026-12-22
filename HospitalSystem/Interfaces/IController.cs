namespace HospitalSystem;

public interface IController<T>
{
    // Create
    public void Add(T item);

    // Read
    public T GetById(int id);
    public List<T> GetAll();

    // Update
    public void Update(int id, T item);

    // Delete
    public T DeleteById(int id);

}
