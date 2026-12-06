using System;

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book()
    {
        Title = "Неизвестно";
        Author = "Неизвестен";
        Year = 0;
    }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
        Year = 2024;
    }

    public void DisplayInfo()
    {
        Console.WriteLine("Название: " + Title);
        Console.WriteLine("Автор: " + Author);
        Console.WriteLine("Год издания: " + Year);
        Console.WriteLine();
    }
}
