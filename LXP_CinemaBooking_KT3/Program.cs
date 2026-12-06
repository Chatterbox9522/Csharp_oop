using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Movie> movies = new List<Movie>()
        {
            new Movie("Интерстеллар", 169),
            new Movie("Mr.Robot", 148),
            new Movie("Матрица", 136)
        };

        CinemaHall hall = new CinemaHall();
        BookingService service = new BookingService();

        Console.Write("Введите имя клиента: ");
        string name = Console.ReadLine();

        Customer customer = new Customer(name);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Сисема бронирование кинотеатра");
            Console.WriteLine("1. Список фильмов");
            Console.WriteLine("2. Показать места");
            Console.WriteLine("3. Забронировать место");
            Console.WriteLine("4. Мои бронирования");
            Console.WriteLine("5. Отменить бронирование");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Список фильмов:");

                for (int i = 0; i < movies.Count; i++)
                {
                    Console.Write((i + 1) + ". ");
                    movies[i].PrintInfo();
                }
            }
            else if (choice == "2")
            {
                hall.ShowSeats();
            }
            else if (choice == "3")
            {
                Console.WriteLine("Выберите фильм:");

                for (int i = 0; i < movies.Count; i++)
                {
                    Console.Write((i + 1) + ". ");
                    movies[i].PrintInfo();
                }

                Console.Write("Номер фильма: ");

                if (!int.TryParse(Console.ReadLine(), out int movieNumber) ||
                    movieNumber < 1 || movieNumber > movies.Count)
                {
                    Console.WriteLine("Неверный номер фильма");
                    continue;
                }

                hall.ShowSeats();

                Console.Write("Введите номер места: ");

                if (!int.TryParse(Console.ReadLine(), out int seatNumber))
                {
                    Console.WriteLine("Неверный номер места");
                    continue;
                }

                bool result = service.BookSeat(
                    customer,
                    movies[movieNumber - 1],
                    hall,
                    seatNumber
                );

                if (result)
                {
                    Console.WriteLine("Бронирование успешно оформлено");
                }
                else
                {
                    Console.WriteLine("Не удалось забронировать место");
                }

                hall.ShowSeats();
            }
            else if (choice == "4")
            {
                customer.ShowBookings();
            }
            else if (choice == "5")
            {
                customer.ShowBookings();

                Console.Write("Введите номер бронирования для отмены: ");

                if (!int.TryParse(Console.ReadLine(), out int bookingNumber))
                {
                    Console.WriteLine("Неверный номер");
                    continue;
                }

                bool result = service.CancelBooking(customer, bookingNumber);

                if (result)
                {
                    Console.WriteLine("Бронирование отменено");
                }
                else
                {
                    Console.WriteLine("Не удалось отменить бронирование");
                }

                hall.ShowSeats();
            }
            else if (choice == "0")
            {
                Console.WriteLine("Работа программы завершена");
                break;
            }
            else
            {
                Console.WriteLine("Такого пункта нет");
            }
        }
    }
}
