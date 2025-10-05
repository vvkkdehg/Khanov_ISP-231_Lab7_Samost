using System.ComponentModel.DataAnnotations;

internal class Car
{
    string Model;
    int Speed;
    int MaxSpeed;

    public Car(string model, int maxSpeed)
    {
        this.Model = model;
        this.MaxSpeed = maxSpeed;
        this.Speed = 0;
    }

    public void Accelerate(int delta)
    {
        if (this.Speed + delta <= this.MaxSpeed)
        {
            this.Speed += delta;
            Console.WriteLine($"Модель: {this.Model}, Текущая скорость: {this.Speed} км/ч");
        }
        else
        {
            Console.WriteLine("Вы не можете разогнать машину выше ее предела"); 
        }
        
    }
    public void Brake()
    {
        this.Speed = 0;
        Console.WriteLine($"После торможения: {this.Speed} км/ч");
    }
}
