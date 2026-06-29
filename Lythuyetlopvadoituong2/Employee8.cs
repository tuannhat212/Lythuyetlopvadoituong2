namespace Lythuyetlopvadoituong2;

public class Employee8 : Person8
{
    protected double salary;
    protected int employeeId;

    public Employee8(string name, int age, double salary, int employeeId) : base(name,age)
    {
        this.salary = salary;
        this.employeeId = employeeId;
    }
}