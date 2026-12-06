struct SimpleDate
{
    public int Day;
    public int Month;
    public int Year;

    public SimpleDate(int day, int month, int year)
    {
        Day = day;
        Month = month;
        Year = year;
    }

    public bool IsLeapYear()
    {
        return Year % 400 == 0 || (Year % 4 == 0 && Year % 100 != 0);
    }
}
