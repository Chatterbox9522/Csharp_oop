using System;

class Program
{
    static void ChangeBookTitle(Book b)
    {
        b.Title = "Идиот";
    }

    static void ReassignBook(Book b)
    {
        b = new Book();
        b.Title = "Новая книга";
        b.Pages = 100;
    }

    static void Main()
    {
        Console.WriteLine("№1");
        Book book = new Book();
        book.Title = "Преступление и наказание";
        book.Pages = 777;
        book.PrintInfo();

        book.Pages = -5;
        book.PrintInfo();

        Console.WriteLine("№2");
        ChangeBookTitle(book);
        book.PrintInfo();

        ReassignBook(book);
        book.PrintInfo();

        Console.WriteLine("№3");
        Rectangle rect = new Rectangle();
        rect.Width = 5;
        rect.Height = 10;
        Console.WriteLine($"Площадь: {rect.Area()}");

        rect.Width = -3;
        Console.WriteLine($"Площадь: {rect.Area()}");

        Console.WriteLine("№4");
        Student student = new Student();
        student.Name = "Санек";
        student.Grade = 5;
        student.Print();

        student.Grade = 7;
        student.Print();

        Console.WriteLine("№5");
        BankAccount acc1 = new BankAccount();
        acc1.Owner = "Пупа";
        acc1.AddMoney(1000);

        BankAccount acc2 = new BankAccount();
        acc2.Owner = "Ромчик";
        acc2.Balance = 250;
        acc2.AddMoney(-50);

        acc1.ShowInfo();
        acc2.ShowInfo();
    }
}