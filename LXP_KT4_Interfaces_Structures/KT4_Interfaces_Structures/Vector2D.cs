using System;

struct Vector2D
{
    public double X;
    public double Y;

    public Vector2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double Length()
    {
        return Math.Sqrt(X * X + Y * Y);
    }

    public Vector2D Normalize()
    {
        double length = Length();

        if (length == 0)
        {
            return new Vector2D(0, 0);
        }

        return new Vector2D(X / length, Y / length);
    }

    public double Dot(Vector2D other)
    {
        return X * other.X + Y * other.Y;
    }
}
