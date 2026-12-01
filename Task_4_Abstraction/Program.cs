namespace Task_4_Abstraction;

class Program
{
    static void Main(string[] args)
    {
        Car car = new Car();
        Bike bike = new Bike();

        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}