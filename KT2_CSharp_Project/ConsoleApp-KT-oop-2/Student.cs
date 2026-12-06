using System;

class Student
{
    private string _name;
    protected int _grade;
    internal string Group;
    protected internal string Status;

    public Student(string name, int grade, string group)
    {
        _name = name;
        _grade = grade;
        Group = group;
        Status = "Обучается";
    }

    private bool CheckName()
    {
        return !string.IsNullOrWhiteSpace(_name);
    }

    protected void IncreaseGrade()
    {
        _grade++;
    }

    internal void ChangeGroup(string group)
    {
        Group = group;
    }

    protected internal void ChangeStatus(string status)
    {
        Status = status;
    }

    public virtual void Print()
    {
        if (CheckName())
        {
            Console.WriteLine("Студент: " + _name);
            Console.WriteLine("Оценка: " + _grade);
            Console.WriteLine("Группа: " + Group);
            Console.WriteLine("Статус: " + Status);
        }
    }
}
