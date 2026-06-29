namespace Lythuyetlopvadoituong2;

public class Teacher3 : Person3
{
    private string subject;
    private int salary;

    public Teacher3(string name, int age, string subject, int salary) : base(name, age)
    {
        this.subject = subject;
        this.salary = salary;
    }
    public void Display()
    {
        Console.WriteLine($"{this.name} {this.age} {this.subject} {this.salary}");
    }
}