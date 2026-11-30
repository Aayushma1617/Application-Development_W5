namespace workshop5;

public abstract class ElectronicDevice
{
    private string _brand;
    private double _price;

    public ElectronicDevice(string brand, double price)
    {
        _brand = brand;
        _price = price;
    }

    public string Brand
    {
        get { return _brand; }
        set { _brand = value; }
    }

    public double Price
    {
        get { return _price; }
        set { _price = value; }
    }

    public abstract void ShowInfo();
}