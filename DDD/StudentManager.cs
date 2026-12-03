using DDD.Models;
using DDD.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DDD;

public class StudentManager
{
    RepositoryContext context = new RepositoryContext();

    public void AddStudent(Student ogrenci)
    {
        var student = GetById(ogrenci.StudentId);
        if (student != null)
        {
            Console.WriteLine($"Hata: {ogrenci.StudentId} ID'ye sahip öğrenci zaten sisteme kayıtlı.");
            return;
        }
        
        context.Students.Add(ogrenci);
        context.SaveChanges();
        Console.WriteLine($"{ogrenci.StudentId} numaralı öğrenci başarıyla kaydedildi!");
    }

    public void UpdateStudent(int id, string newName, double newGPA)
    {
        var student = GetById(id);
        if (student == null)
        {
            Console.WriteLine($"Hata: {id} ID'ye sahip öğrenci kaydı bulunamadı.");
            return;
        }

        student.Name = newName;
        student.GPA = newGPA;
        context.Students.Update(student);
        context.SaveChanges();
        Console.WriteLine($"{id} numaralı öğrenci güncellendi.");
    }

    public void ListStudents()
    {
        var students = context.Students.ToList();
        if (students.Count == 0)
        {
            Console.WriteLine("Hata: Sistemde kayıtlı herhangi bir öğrenci bulunamadı.");
            return;
        }

        Console.WriteLine("|   ID    |   NAME   |   GPA   |");
        students.ForEach(s => Console.WriteLine($"|  {s.StudentId,-5}  |  {s.Name,-6}  |  {s.GPA,-5}  |"));
    }

    public void DeleteAllStudents()
    {
        context.Students.ExecuteDelete();
        context.SaveChanges();
        System.Console.WriteLine("Tüm öğrenci kayıtları veritabanından silindi.");
    }

    public void DeleteById(int id)
    {
        var temp = GetById(id);
        if (temp != null)
        {
            context.Students.Remove(temp);
            context.SaveChanges();
            System.Console.WriteLine($"{temp.StudentId} ID'ye sahip öğrenci kaydı başarıyla silindi!");
            return;
        }
        System.Console.WriteLine($"Hata: {id} ID'ye sahip öğrenci kaydı bulunamadı.");
        return;
    }

    public void DisplayById(int id)
    {
        var temp = GetById(id);
        if (temp != null) System.Console.WriteLine(temp);
        else System.Console.WriteLine($"Hata: {id} ID'ye sahip öğrenci kaydı bulunamadı.");
    }

    public Student? GetById(int id)
    {
        return context.Students.FirstOrDefault(ogr => ogr.StudentId == id);
    }
}
