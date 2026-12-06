struct Color
{
    public int R;
    public int G;
    public int B;

    public Color(int r, int g, int b)
    {
        R = r;
        G = g;
        B = b;
    }

    public string ToHex()
    {
        int red = System.Math.Clamp(R, 0, 255);
        int green = System.Math.Clamp(G, 0, 255);
        int blue = System.Math.Clamp(B, 0, 255);

        return "#" + red.ToString("X2") + green.ToString("X2") + blue.ToString("X2");
    }
}
