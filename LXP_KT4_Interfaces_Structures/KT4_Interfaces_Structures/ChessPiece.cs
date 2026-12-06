struct ChessPiece
{
    public string Name;
    public string Position;

    public ChessPiece(string name, string position)
    {
        Name = name;
        Position = position;
    }

    public void Move(string newPosition)
    {
        Position = newPosition;
    }
}
