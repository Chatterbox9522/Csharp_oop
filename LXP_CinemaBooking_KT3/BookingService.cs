class BookingService
{
    public bool BookSeat(Customer customer, Movie movie, CinemaHall hall, int seatNumber)
    {
        Seat seat = hall.GetSeat(seatNumber);

        if (seat == null)
        {
            return false;
        }

        if (!seat.Reserve())
        {
            return false;
        }

        Booking booking = new Booking(movie, seat);
        customer.AddBooking(booking);

        return true;
    }

    public bool CancelBooking(Customer customer, int bookingNumber)
    {
        if (bookingNumber < 1 || bookingNumber > customer.Bookings.Count)
        {
            return false;
        }

        Booking booking = customer.Bookings[bookingNumber - 1];

        booking.Seat.Cancel();
        customer.RemoveBooking(booking);

        return true;
    }
}
