namespace Task_5_OOP;

abstract class ElectronicDevice
{
    private string brand;
    private double price;

    public ElectronicDevice(string brand, double price)
    {
        Brand = brand;
        Price = price;
    }

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    public abstract void ShowInfo();
}