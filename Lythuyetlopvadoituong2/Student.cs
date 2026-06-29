namespace Lythuyetlopvadoituong2;

public class Student : Person
{
    private int id;

    public Student(string name, int age, int studenId) : base(name, age)
    {
        id = studenId;
    }
    public void Display()
    {
        Console.WriteLine($"{name} ID:{id} is a {age} years old.");
    }
}