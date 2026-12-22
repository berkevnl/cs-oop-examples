namespace HospitalSystem;

public class PatientController : IController<Patient>
{
    private List<Patient> _context;

    public PatientController()
    {
        _context = new List<Patient>();
    }
    public void Add(Patient item)
    {
        if (item == null) throw new Exception("Item can't be null!");
        _context.Add(item);
    }

    public Patient DeleteById(int id)
    {
        var result = GetById(id);
        _context.Remove(result);
        return result;
    }

    public List<Patient> GetAll()
    {
        return _context;
    }

    public Patient GetById(int id)
    {
        var result = _context.Where(item=>item.Id.Equals(id)).FirstOrDefault();
        if (result == null) throw new Exception($"Given id {id} not found!");
        return result;
    }

    public void Update(int id, Patient item)
    {
        var result = GetById(id);
        
        if (item.Name != null) result.Name = item.Name;
        if (item.Surname != null) result.Surname = item.Surname;
        if (item.Phone != null) result.Phone =  item.Phone;
    }
}
