using Library;

Book book1 = new Book("Dennis", 1, "C Programming Book");

book1.DisplayInfo();

System.Console.WriteLine($"Ödemeniz gereken tutar: {book1.CalculateLateFee(10)}");

System.Console.WriteLine();

DVD dvd1 = new DVD(32.45, 2, "Titanic");
dvd1.Duration = 135;

dvd1.DisplayInfo();

System.Console.WriteLine($"Ödemeniz gereken tutar: {dvd1.CalculateLateFee(5)}");