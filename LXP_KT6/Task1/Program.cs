using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1. Обмен значений");

        int x = 5;
        int y = 10;

        Console.WriteLine($"Исходные значения: x = {x}, y = {y}");

        SwapWithoutRef(x, y);
        Console.WriteLine($"После SwapWithoutRef: x = {x}, y = {y}");
        Console.WriteLine();

        SwapWithRef(ref x, ref y);
        Console.WriteLine($"После SwapWithRef: x = {x}, y = {y}");
        Console.WriteLine();

        Console.WriteLine("Задание 2. Сброс значения ссылочного типа");

        Person person1 = new Person("Алексей", 30);
        Person person2 = new Person("Мария", 25);

        Console.WriteLine("Исходные данные:");
        PrintPerson(person1);
        PrintPerson(person2);

        Console.WriteLine();
        Console.WriteLine("Попытка сброса без ref");

        ResetPersonWithoutRef(person1);

        if (person1 != null)
            Console.WriteLine($"person1 не null: Name: {person1.Name}, Age: {person1.Age}");

        Console.WriteLine();
        Console.WriteLine("Попытка сброса с ref");

        ResetPersonWithRef(ref person2);

        if (person2 == null)
            Console.WriteLine("person2 is null: Name: null, Age: null");

        Console.WriteLine();
        Console.WriteLine("Изменение состояния объекта без ref");

        Person person3 = new Person("Петр", 25);
        ChangePerson(person3);
        PrintPerson(person3);
    }

    static void SwapWithoutRef(int a, int b)
    {
        int temp = a;
        a = b;
        b = temp;
        Console.WriteLine($"Внутри SwapWithoutRef: a = {a}, b = {b}");
    }

    static void SwapWithRef(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
        Console.WriteLine($"Внутри SwapWithRef: a = {a}, b = {b}");
    }

    static void ResetPersonWithoutRef(Person person)
    {
        person = null;
        Console.WriteLine("Внутри ResetPersonWithoutRef: person установлен в null.");
    }

    static void ResetPersonWithRef(ref Person person)
    {
        person = null;
        Console.WriteLine("Внутри ResetPersonWithRef: person установлен в null.");
    }

    static void ChangePerson(Person person)
    {
        person.Name = "Петр";
        person.Age = 30;
    }

    static void PrintPerson(Person person)
    {
        Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
    }
}
