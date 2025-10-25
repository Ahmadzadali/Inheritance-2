namespace Inheritance2.Models;
internal class Cat : Animal
{
    public string Color;
    public Cat(string name,byte age,string sound,string color):base(name, age, sound)
    {
        Color= color;
    }
    public  override void GetInfo()
    {
        Console.WriteLine($"Name:{Name},Age:{Age},Sound:{Sound},Color:{Color}");
    }
}
