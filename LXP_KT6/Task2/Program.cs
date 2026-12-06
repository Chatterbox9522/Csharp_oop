using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Кейс 1. Модификация массива через указатель");

        int[] numbers = { 1, 2, 3, 4, 5 };

        Console.Write("До: ");
        foreach (int number in numbers)
            Console.Write(number + " ");

        Console.WriteLine();

        unsafe
        {
            fixed (int* p = numbers)
            {
                for (int i = 0; i < numbers.Length; i++)
                    *(p + i) += 10;
            }
        }

        Console.Write("После: ");
        foreach (int number in numbers)
            Console.Write(number + " ");

        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine("Кейс 2. Работа с указателем на указатель");

        int x = 50;

        unsafe
        {
            int* p = &x;
            int** pp = &p;

            Console.WriteLine($"Адрес x: 0x{(ulong)&x:X}");
            Console.WriteLine($"Адрес p: 0x{(ulong)&p:X}");
            Console.WriteLine($"Значение x до: {x}");

            **pp = 999;

            Console.WriteLine($"Значение x после изменения через **pp: {x}");
        }
    }
}
