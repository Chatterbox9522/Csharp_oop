class Rectangle
{
    private double _width = 1;
    private double _height = 1;

    public double Width
    {
        get { return _width; }
        set
        {
            if (value > 0)
                _width = value;
        }
    }

    public double Height
    {
        get { return _height; }
        set
        {
            if (value > 0)
                _height = value;
        }
    }

    public double Area()
    {
        return _width * _height;
    }
}