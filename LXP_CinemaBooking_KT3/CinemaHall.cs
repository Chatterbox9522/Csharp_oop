using System;
using System.Collections.Generic;

class CinemaHall
{
    public List<Seat> Seats { get; set; }

    public CinemaHall()
    {
        Seats = new List<Seat>();

        for (int i = 1; i <= 10; i++)
        {
            Seats.Add(new Seat(i));
        }
    }

    public Seat GetSeat(int number)
    {
        foreach (Seat seat in Seats)
        {
            if (seat.Number == number)
            {
                return seat;
            }
        }

        return null;
    }

    public void ShowSeats()
    {
        Console.WriteLine("Схема зала:");

        foreach (Seat seat in Seats)
        {
            string status = seat.IsOccupied ? "Занято" : "Свободно";
            Console.Write("[" + seat.Number + ": " + status + "] ");
        }

        Console.WriteLine();
    }
}
