class Motorcycle : Vehicle, IDrivable
{
    private bool hasSidecar;

    public bool HasSidecar
    {
        get { return hasSidecar; }
        set { hasSidecar = value; }
    }

    public Motorcycle(string brand, string model, int year, bool hasSidecar)
        : base(brand, model, year)
    {
        this.hasSidecar = hasSidecar;
    }

    public override void StartEngine()
    {
        Console.WriteLine("Двигатель мотоцикла заведён");
    }

    public override string GetInfo()
    {
        string sidecarInfo = HasSidecar ? "есть" : "нет";
        return $"{base.GetInfo()}, коляска: {sidecarInfo}";
    }

    public void Drive()
    {
        Console.WriteLine("Мотоцикл едет по дороге");
    }
}