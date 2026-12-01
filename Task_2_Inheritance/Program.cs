namespace Task_2_Inheritance;

class Program
{
    static void Main(string[] args)
    {
        Car car = new Car("Toyota", 180, 5);
        Motorcycle bike = new Motorcycle("Yamaha", 150, false);

        // Base class methods reused by both derived classes
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}