namespace workshop5;

public class Teacher
{
    public string Name { get; set; }

    public Teacher(string name)
    {
        Name = name;
    }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // not virtual, so child classes can't override it
    public void SalaryInfo()
    {
        Console.WriteLine($"{Name} receives a monthly salary.");
    }
}