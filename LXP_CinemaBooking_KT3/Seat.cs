class Seat
{
    public int Number { get; set; }
    public bool IsOccupied { get; private set; }

    public Seat(int number)
    {
        Number = number;
        IsOccupied = false;
    }

    public bool Reserve()
    {
        if (IsOccupied)
        {
            return false;
        }

        IsOccupied = true;
        return true;
    }

    public void Cancel()
    {
        IsOccupied = false;
    }
}
