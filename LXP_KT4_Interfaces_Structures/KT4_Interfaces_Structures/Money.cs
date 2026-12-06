struct Money
{
    public long Rubles;
    public int Kopecks;

    public Money(long rubles, int kopecks)
    {
        long total = rubles * 100 + kopecks;
        Rubles = total / 100;
        Kopecks = (int)(total % 100);
    }

    private long TotalKopecks()
    {
        return Rubles * 100 + Kopecks;
    }

    public Money Add(Money other)
    {
        long total = TotalKopecks() + other.TotalKopecks();
        return new Money(total / 100, (int)(total % 100));
    }

    public Money Subtract(Money other)
    {
        long total = TotalKopecks() - other.TotalKopecks();
        return new Money(total / 100, (int)(total % 100));
    }

    public bool IsGreaterThan(Money other)
    {
        return TotalKopecks() > other.TotalKopecks();
    }

    public bool IsLessThan(Money other)
    {
        return TotalKopecks() < other.TotalKopecks();
    }

    public override string ToString()
    {
        return Rubles + " руб. " + System.Math.Abs(Kopecks) + " коп.";
    }
}
