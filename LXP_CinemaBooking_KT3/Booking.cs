class Booking
{
    public Movie Movie { get; set; }
    public Seat Seat { get; set; }

    public Booking(Movie movie, Seat seat)
    {
        Movie = movie;
        Seat = seat;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Фильм: " + Movie.Title);
        Console.WriteLine("Место: " + Seat.Number);
    }
}
