namespace HospitalSystem;

public static class PersonController
{
    private static List<Person> _context;
    
    static PersonController()
    {
        _context = new List<Person>();
    }

    public static void Add(Person item)
    {
        if (item == null) throw new Exception("Item can't be null!");
        _context.Add(item);
    }

    public static Person DeleteById(int id)
    {
        var result = GetById(id);
        _context.Remove(result);
        return result;
    }

    public static List<Person> GetAll()
    {
        return _context;
    }

    public static Person GetById(int id)
    {
        var result = _context.Where(item=>item.Id.Equals(id)).FirstOrDefault();
        if (result == null) throw new Exception($"Given id {id} not found!");
        return result;
    }

    public static void Update(int id, Person item)
    {
        var result = GetById(id);
        
        if (item.Name != null) result.Name = item.Name;
        if (item.Surname != null) result.Surname = item.Surname;
        if (item.Phone != null) result.Phone =  item.Phone;
    }
}
