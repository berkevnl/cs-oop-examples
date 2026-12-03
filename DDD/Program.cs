using System.Data.Common;
using DDD;
using DDD.Models;
using DDD.Repositories;

var StudentManager = new StudentManager();

while (true)
{
    System.Console.WriteLine("\n--- ÖĞRENCİ YÖNETİM SİSTEMİ ---\n" + 
                        "0. Çıkış\n" +
                        "1. Öğrenci Ekle\n" +
                        "2. Öğrenci Güncelle\n" +
                        "3. Tüm Öğrencileri Listele\n" +
                        "4. Tüm Öğrencileri Sil\n" +
                        "5. Belirli Öğrenciyi Sil\n" +
                        "6. Belirli Öğrenci Bilgisini Göster\n"
                        );

    System.Console.WriteLine("Yukarıdaki işlemlerden birisini seçin:");
    var choice = Convert.ToInt32(Console.ReadLine());

    if (choice < 0 || choice > 6) throw new InvalidOperationException("Geçersiz işlem seçtiniz.");

    switch (choice)
    {
        case 1:
        {
            System.Console.WriteLine("Öğrenci ID girin: ");
            int id = Convert.ToInt32(Console.ReadLine());

            StudentManager.AddStudent(ReadStudentDetails(id));
            break;
        }
        case 2:
        {
            System.Console.WriteLine("Öğrenci ID girin: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Student student = ReadStudentDetails(id);

            StudentManager.UpdateStudent(id, student.Name, student.GPA);
            break;
        }
        case 3:
        {
            StudentManager.ListStudents();
            break;
        }
        case 4:
        {
            StudentManager.DeleteAllStudents();
            break;     
        }
        case 5:
        {
            System.Console.WriteLine("Öğrenci ID girin: ");
            int id = Convert.ToInt32(Console.ReadLine());

            StudentManager.DeleteById(id);  
            break;
        }
        case 6:
        {
            System.Console.WriteLine("Öğrenci ID girin: ");
            int id = Convert.ToInt32(Console.ReadLine());

            StudentManager.DisplayById(id);
            break;
        }
        case 0:
            System.Console.WriteLine("Çıkış yapılıyor...");
            return;
    };
}

static Student ReadStudentDetails(int id)
{
    System.Console.WriteLine($"Öğrenci adını girin: ");
    string? name = Console.ReadLine();
    System.Console.WriteLine($"Öğrenci GPA değerini girin:");
    double GPA = Convert.ToDouble(Console.ReadLine());

    return new Student(id, name, GPA);
}