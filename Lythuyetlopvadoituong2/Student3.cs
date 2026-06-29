namespace Lythuyetlopvadoituong2;

public class Student3 : Person3
{
    private int studentId;
    private double GPA;
    public Student3(string name,int age, int studentId, double GPA) : base(name,age) 
    {
        this.studentId = studentId;
        this.GPA = GPA;
    } 

    public void Display()
    {
        Console.WriteLine($"{this.name} {this.age} {this.studentId} {this.GPA}");
    }
}