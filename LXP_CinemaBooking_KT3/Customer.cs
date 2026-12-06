using System.Collections.Generic;

class Customer
{
    public string Name { get; set; }
    public List<Booking> Bookings { get; set; }

    public Customer(string name)
    {
        Name = name;
        Bookings = new List<Booking>();
    }

    public void AddBooking(Booking booking)
    {
        Bookings.Add(booking);
    }

    public void RemoveBooking(Booking booking)
    {
        Bookings.Remove(booking);
    }

    public void ShowBookings()
    {
        Console.WriteLine("Бронирования клиента: " + Name);

        if (Bookings.Count == 0)
        {
            Console.WriteLine("Бронирований нет.");
            return;
        }

        for (int i = 0; i < Bookings.Count; i++)
        {
            Console.WriteLine((i + 1) + ".");
            Bookings[i].PrintInfo();
        }
    }
}
