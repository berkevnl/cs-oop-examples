using InterfaceApp;

Classroom cs101 = new Classroom();

cs101.Add(new Student("Murat Yuce", 3.42));
cs101.Add(new Student("Eren Demir", 2.58));
cs101.Add(new Student("Ayse Karaman", 2.89));

System.Console.WriteLine("--- SIRALAMADAN ÖNCE ---");

cs101.GetAll();

System.Console.WriteLine("--- SIRALAMADAN SONRA ---");

cs101.Sort();
cs101.GetAll();

