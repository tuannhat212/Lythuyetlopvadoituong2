namespace Lythuyetlopvadoituong2;

public class Car : Vehicle
{
    private int numberOfDoors;

    public Car(int NumberOfDoors, string brand, int year) : base(brand, year)
    {
        numberOfDoors = NumberOfDoors;
    }

    public void Display()
    {
        Console.WriteLine($"Car Brand: {brand}, Year: {year}, Doors: {numberOfDoors}");
    }
}