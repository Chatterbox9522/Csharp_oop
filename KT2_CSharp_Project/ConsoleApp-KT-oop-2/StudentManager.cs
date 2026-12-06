using System;

class StudentManager
{
    public void ChangeStudentInfo(Student student)
    {
        student.ChangeGroup("ИТ-СОИП-25-ПР1");
        student.Status = "Активный студент";
    }

    public void PrintGroup(Student student)
    {
        Console.WriteLine("Группа студента: " + student.Group);
    }
}
