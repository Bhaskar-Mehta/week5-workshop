namespace Task_3_Polymorphism;

class Program
{
    static void Main(string[] args)
    {
        // Overloading
        Printer printer = new Printer();
        printer.Print("Hello");
        printer.Print(42);
        printer.Print("Hi", 3);

        Console.WriteLine();

        // Overriding
        NepaliTeacher nt = new NepaliTeacher("Ram");
        EnglishTeacher et = new EnglishTeacher("John");

        nt.Teaching();
        nt.SalaryInfo();
        et.Teaching();
        et.SalaryInfo();
    }
}