using System;

class Student
{
    public string Name;
    private int _grade = 1;

    public int Grade
    {
        get { return _grade; }
        set
        {
            if (value >= 1 && value <= 5)
                _grade = value;
        }
    }

    public void Print()
    {
        Console.WriteLine("Студент: " + Name + ", оценка: " + _grade);
    }
}