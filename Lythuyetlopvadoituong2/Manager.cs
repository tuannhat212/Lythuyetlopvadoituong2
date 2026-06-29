namespace Lythuyetlopvadoituong2;

public class Manager : Employee
{
    private string department;
    public Manager(string department,string name, int salary) : base(name, salary)
    {
        this.department = department;
    }
}