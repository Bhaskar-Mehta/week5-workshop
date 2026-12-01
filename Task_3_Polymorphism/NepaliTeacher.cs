namespace Task_3_Polymorphism;

class NepaliTeacher : Teacher
{
    public NepaliTeacher(string name) : base(name) { }

    public override void Teaching()
    {
        Console.WriteLine($"{Name}: Teacher teaches in Nepali");
    }
}