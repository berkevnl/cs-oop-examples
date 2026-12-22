using System.Diagnostics.Tracing;

namespace HospitalSystem;

public class DoctorController : IController<Doctor>
{
    private List<Doctor> _context;

    public DoctorController()
    {
        _context = new List<Doctor>();
    }

    public void Add(Doctor item)
    {
        if (item == null) throw new Exception("Item can't be null!");
        _context.Add(item);
    }

    public Doctor DeleteById(int id)
    {
        var result = GetById(id);
        _context.Remove(result);
        return result;
    }

    public List<Doctor> GetAll()
    {
        return _context;
    }

    public Doctor GetById(int id)
    {
        // LiNQ
        // var result = _context.Where(item=>item.Id.Equals(id)).FirstOrDefault();

        foreach (var item in _context)
        {
            if (item.Id == id) return item;
        }
        throw new Exception($"Given id {id} not found!");
    }

    public void Update(int id, Doctor item)
    {
        var result = GetById(id);
        
        if (item.Name != null) result.Name = item.Name;
        if (item.Surname != null) result.Surname = item.Surname;
        if (item.Phone != null) result.Phone =  item.Phone;
    }
}
