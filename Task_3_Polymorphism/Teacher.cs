namespace Task_3_Polymorphism;

class Teacher
{
    public string Name { get; set; }

    public Teacher(string name)
    {
        Name = name;
    }

    public virtual void Teaching()
    {
        Console.WriteLine($"{Name}: Teacher teaches in English");
    }

    // not virtual, so child classes cannot override it
    public void SalaryInfo()
    {
        Console.WriteLine($"{Name}: Salary info is the same for all teachers.");
    }
}