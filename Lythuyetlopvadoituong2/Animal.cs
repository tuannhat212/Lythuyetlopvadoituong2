namespace Lythuyetlopvadoituong2;

public class Animal
{
    protected string name;

    public Animal(string name)
    {
        this.name = name;
    }
    public void Eat()
    {
        Console.WriteLine($"{name} eats.");
    }
}