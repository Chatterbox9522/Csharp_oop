struct ComplexNumber
{
    public double Real;
    public double Imag;

    public ComplexNumber(double real, double imag)
    {
        Real = real;
        Imag = imag;
    }

    public ComplexNumber Add(ComplexNumber other)
    {
        return new ComplexNumber(Real + other.Real, Imag + other.Imag);
    }

    public ComplexNumber Subtract(ComplexNumber other)
    {
        return new ComplexNumber(Real - other.Real, Imag - other.Imag);
    }

    public ComplexNumber Multiply(ComplexNumber other)
    {
        double real = Real * other.Real - Imag * other.Imag;
        double imag = Real * other.Imag + Imag * other.Real;

        return new ComplexNumber(real, imag);
    }

    public override string ToString()
    {
        return Real + " + " + Imag + "i";
    }
}
