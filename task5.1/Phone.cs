namespace workshop5;

public class Phone : ElectronicDevice
{
    public Phone(string brand, double price) : base(brand, price) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"Phone - Brand: {Brand}, Price: {Price}");
    }
}