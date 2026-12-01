namespace Task_3_Polymorphism;

class EnglishTeacher : Teacher
{
    public EnglishTeacher(string name) : base(name) { }
    // no override needed, it uses Teacher's Teaching()
}