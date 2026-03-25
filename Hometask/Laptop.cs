namespace Hometask;

public class Laptop : Computer
{
    public double Weight { get; set; }

    public Laptop(int ram, int storage, string keyboard, double weight)
        : base(ram, storage, keyboard)
    {
        Weight = weight;
    }

    public string GetWeight()
    {
        return $"Вес: {Weight} кг";
    }
}