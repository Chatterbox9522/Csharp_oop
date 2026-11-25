using System;

class Book
{
    public string Title;
    private int _pages = 1;

    public int Pages
    {
        get { return _pages; }
        set
        {
            if (value >= 1)
                _pages = value;
        }
    }

    public void PrintInfo()
    {
        Console.WriteLine("Книга: " + Title + ", страниц: " + _pages);
    }
}