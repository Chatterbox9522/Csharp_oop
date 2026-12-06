class Car : Vehicle, IDrivable
{
    private int numberOfDoors;

    public int NumberOfDoors
    {
        get { return numberOfDoors; }
        set { numberOfDoors = value; }
    }

    public Car(string brand, string model, int year, int numberOfDoors)
        : base(brand, model, year)
    {
        this.numberOfDoors = numberOfDoors;
    }

    public override void StartEngine()
    {
        Console.WriteLine("Двигатель автомобиля заведён");
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, количество дверей: {NumberOfDoors}";
    }

    public void Drive()
    {
        Console.WriteLine("Автомобиль едет по дороге");
    }
}