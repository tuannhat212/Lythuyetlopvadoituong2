namespace Lythuyetlopvadoituong2;

public class Person3
{
    protected string name;
    protected int age;

    public Person3(string name, int age)
    {
        this.name = name; 
        this.age = age;
    }
    public void Display()
    {
        Console.WriteLine(name);
        Console.WriteLine(age);
    }
}