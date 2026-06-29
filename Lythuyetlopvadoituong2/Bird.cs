namespace Lythuyetlopvadoituong2;

public class Bird : Animal
{
    public Bird(string name) : base(name)
    {}
    public void Fly()
    {
        Console.WriteLine($"{name} flies.");
    }
}