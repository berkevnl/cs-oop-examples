namespace HospitalSystem;

public class Person
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Phone { get; set; }
    public string FullName => Name + " " + Surname;

    public Person(int id, string name, string surname, string phone)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Phone = phone;
    }

    // Yapı (parametre sayısı) değişiyorsa overload, yapı aynı kalıyor ancak içeriği değişiyorsa override
    public override string ToString()
    {
        return $"{Id} - {FullName} - {Phone} ";
    }
    
}
