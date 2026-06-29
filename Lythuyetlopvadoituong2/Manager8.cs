namespace Lythuyetlopvadoituong2;

public class Manager8 : Employee8
{
    private double bonus;
    public Manager8(string name, int age, double salary, int employeeId, double bonus) : base(name, age, salary, employeeId)
    {
        this.bonus = bonus;
    }
    public void Display()
    {
        double totalIncome = salary + bonus;
        Console.WriteLine($"Manager: {name}");
        Console.WriteLine($"Salary: {salary}, Bonus: {bonus}");
        Console.WriteLine($"Total Income: {totalIncome}");
    }
}