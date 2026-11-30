namespace workshop5;

public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price) { }

    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} smartphone camera is enabled.");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone - Brand: {Brand}, Price: {Price}");
    }
}