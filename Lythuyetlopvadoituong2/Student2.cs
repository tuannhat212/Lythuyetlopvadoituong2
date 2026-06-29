namespace Lythuyetlopvadoituong2;

public class Student2 : Person2
{
    public Student2(string address) : base(address) { }

    public void Display()
    {
        Console.WriteLine($"Address: {address}");
    }
}