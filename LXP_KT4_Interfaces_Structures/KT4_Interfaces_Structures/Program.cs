using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1. Интерфейсы");

        List<INotifier> notifiers = new List<INotifier>
        {
            new EmailNotifier(),
            new SmsNotifier(),
            new TelegramNotifier()
        };

        foreach (var notifier in notifiers)
        {
            notifier.Send("Интерфейсы - это круто!");
        }

        Console.WriteLine();
        Console.WriteLine("Уровень 1. Базовые структуры");

        Point point1 = new Point(2, 3);
        Point point2 = new Point(5, 7);

        Console.Write("Первая точка: ");
        point1.Print();
        Console.Write("Вторая точка: ");
        point2.Print();
        Console.WriteLine("Расстояние: " + point1.DistanceTo(point2));

        Rectangle rectangle = new Rectangle(5, 3);
        Console.WriteLine("Площадь прямоугольника: " + rectangle.Area());
        Console.WriteLine("Периметр прямоугольника: " + rectangle.Perimeter());

        Book book = new Book("Преступление и наказание", "Фёдор Достоевский", 1866);
        book.PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Уровень 2. Средние структуры");

        ComplexNumber number1 = new ComplexNumber(3, 2);
        ComplexNumber number2 = new ComplexNumber(1, 4);

        Console.WriteLine("Сложение: " + number1.Add(number2));
        Console.WriteLine("Вычитание: " + number1.Subtract(number2));
        Console.WriteLine("Умножение: " + number1.Multiply(number2));

        Color color = new Color(255, 128, 0);
        Console.WriteLine("Цвет RGB: " + color.ToHex());

        SimpleDate date = new SimpleDate(6, 12, 2024);
        Console.WriteLine("Год високосный: " + date.IsLeapYear());

        Console.WriteLine();
        Console.WriteLine("Уровень 3. Продвинутые структуры");

        Vector2D vector = new Vector2D(3, 4);
        Vector2D normalized = vector.Normalize();
        Vector2D secondVector = new Vector2D(2, 1);

        Console.WriteLine("Длина вектора: " + vector.Length());
        Console.WriteLine("Нормализованный вектор: (" + normalized.X + "; " + normalized.Y + ")");
        Console.WriteLine("Скалярное произведение: " + vector.Dot(secondVector));

        Money money1 = new Money(100, 50);
        Money money2 = new Money(25, 75);

        Console.WriteLine("Сумма денег: " + money1.Add(money2));
        Console.WriteLine("Разность денег: " + money1.Subtract(money2));
        Console.WriteLine("Первая сумма больше второй: " + money1.IsGreaterThan(money2));
        Console.WriteLine("Первая сумма меньше второй: " + money1.IsLessThan(money2));

        Triangle triangle = new Triangle(
            new Point(0, 0),
            new Point(4, 0),
            new Point(0, 3)
        );

        Console.WriteLine("Стороны треугольника: " +
                          triangle.SideA() + ", " +
                          triangle.SideB() + ", " +
                          triangle.SideC());
        Console.WriteLine("Периметр треугольника: " + triangle.Perimeter());
        Console.WriteLine("Площадь треугольника: " + triangle.Area());

        Point3D point3D1 = new Point3D(1, 2, 3);
        Point3D point3D2 = new Point3D(4, 6, 3);

        Console.WriteLine("Расстояние между точками 3D: " + point3D1.DistanceTo(point3D2));

        Console.WriteLine();
        Console.WriteLine("Дополнительные задания");

        ChessPiece chessPiece = new ChessPiece("Конь", "E4");
        chessPiece.Move("F6");
        Console.WriteLine(chessPiece.Name + " переместился на " + chessPiece.Position);

        GeoPoint geoPoint1 = new GeoPoint(55.7558, 37.6173);
        GeoPoint geoPoint2 = new GeoPoint(59.9343, 30.3351);

        Console.WriteLine("Расстояние между GPS точками: " +
                          geoPoint1.DistanceTo(geoPoint2) + " км.");
    }
}