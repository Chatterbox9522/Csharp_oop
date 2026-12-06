using System;

struct Triangle
{
    public Point A;
    public Point B;
    public Point C;

    public Triangle(Point a, Point b, Point c)
    {
        A = a;
        B = b;
        C = c;
    }

    public double SideA()
    {
        return B.DistanceTo(C);
    }

    public double SideB()
    {
        return A.DistanceTo(C);
    }

    public double SideC()
    {
        return A.DistanceTo(B);
    }

    public double Perimeter()
    {
        return SideA() + SideB() + SideC();
    }

    public double Area()
    {
        double halfPerimeter = Perimeter() / 2;
        double a = SideA();
        double b = SideB();
        double c = SideC();

        double value = halfPerimeter * (halfPerimeter - a) *
                       (halfPerimeter - b) * (halfPerimeter - c);

        return Math.Sqrt(Math.Max(0, value));
    }
}
