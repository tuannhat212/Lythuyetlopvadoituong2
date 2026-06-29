namespace Lythuyetlopvadoituong2;

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {}
    public void Bark()
    {
        Console.WriteLine($"{name} barks.");
    }
}