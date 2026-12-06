using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Часть 1. Обобщённый класс");

        Box<int> numberBox = new Box<int>();
        numberBox.Put(42);

        Box<string> stringBox = new Box<string>();
        stringBox.Put("Hello");

        Console.WriteLine($"Число в коробке: {numberBox.Get()}");
        Console.WriteLine($"Строка в коробке: {stringBox.Get()}");

        Console.WriteLine();

        Console.WriteLine("Часть 2. Обобщённый метод");

        int a = 5;
        int b = 10;

        Utils.Swap(ref a, ref b);

        Console.WriteLine($"Числа после Swap: {a}, {b}");

        string first = "Hello";
        string second = "World";

        Utils.Swap(ref first, ref second);

        Console.WriteLine($"Строки после Swap: {first}, {second}");

        Console.WriteLine();

        Console.WriteLine("Часть 3. Пара значений");

        Pair<int, string> pair = new Pair<int, string>(5, "Hello");

        Console.WriteLine($"Первое значение: {pair.First}, Второе значение: {pair.Second}");
    }
}
