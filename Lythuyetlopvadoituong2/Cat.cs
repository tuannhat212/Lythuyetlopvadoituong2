namespace Lythuyetlopvadoituong2;

public class Cat : Animal
{
    public Cat(string name) : base(name)
    {}
    public void Meow()
    {
        Console.WriteLine($"{name} meows.");
    }
}