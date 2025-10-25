namespace Inheritance2.Models;
internal class Cat : Animal
{
    public string Color;
    public Cat(string name,byte age,string sound,string color):base(name, age, sound)
    {
        while (string.IsNullOrWhiteSpace(color) ||  color.Any(char.IsDigit))
        {
            Console.WriteLine("Color cannot be empty or cannot be number. Please enter again:");
            color = Console.ReadLine();
        }
        Color = color;
    }
    public  override void GetInfo()
    {
        Console.WriteLine($"Name:{Name},Age:{Age},Sound:{Sound},Color:{Color}");
    }
}
