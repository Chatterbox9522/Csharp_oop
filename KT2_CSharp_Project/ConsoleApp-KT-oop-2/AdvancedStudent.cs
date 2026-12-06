using System;

class AdvancedStudent : Student
{
    public AdvancedStudent(string name, int grade, string group)
        : base(name, grade, group)
    {
    }

    public void ImproveGrade()
    {
        IncreaseGrade();
    }

    public void SetStatus(string status)
    {
        ChangeStatus(status);
    }

    public override void Print()
    {
        Console.WriteLine("Продвинутый студент:");
        base.Print();
    }
}
