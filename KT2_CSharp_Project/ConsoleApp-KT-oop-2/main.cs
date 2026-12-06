using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1");

        Student student = new Student("Арсений", 4, "ИТ-СОИП");
        student.Print();

        Console.WriteLine();

        AdvancedStudent advancedStudent = new AdvancedStudent("Романко", 4, "ИТ-СОИП");
        advancedStudent.ImproveGrade();
        advancedStudent.SetStatus("Отличник");
        advancedStudent.Print();

        Console.WriteLine();

        StudentManager manager = new StudentManager();
        manager.ChangeStudentInfo(student);
        manager.PrintGroup(student);
        student.Print();

        Console.WriteLine();
        Console.WriteLine("Задание 2");

        Book book1 = new Book();
        Book book2 = new Book("Преступление и наказание", "Фёдор Достоевский", 1866);
        Book book3 = new Book("РНБ Клуб", "Роберт Плаудис");

        book1.DisplayInfo();
        book2.DisplayInfo();
        book3.DisplayInfo();
    }
}
