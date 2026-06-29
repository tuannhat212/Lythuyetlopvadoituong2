namespace Lythuyetlopvadoituong2;

public class Enemy
{
    protected  string name;
    protected int health;
    protected int damage;

    public Enemy(string name)
    {
        this.name = name;
    }
    public void Run()
    {
        Console.WriteLine($"{name} is running...");
    }

    public void Die()
    {
        Console.WriteLine($"{name} is dead.");
    }
}