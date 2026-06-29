namespace Lythuyetlopvadoituong2;

public class NamDoc : Enemy
{
    private string Name;
    public NamDoc(string Name) : base(Name)
    {
        Console.WriteLine($"{name} is created.");
    }
    public void Jump()
    {
        Console.WriteLine($"{name} is jumped.");
    }

    public void Run()
    {
        Console.WriteLine($"{name}NamDoc is running .");
    }
}