struct Book
{
    public string Title;
    public string Author;
    public int Year;

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void PrintInfo()
    {
        Console.WriteLine(Title + " — " + Author + " (" + Year + ")");
    }
}
