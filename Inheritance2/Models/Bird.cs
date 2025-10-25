namespace Inheritance2.Models;

internal class Bird: Animal
{
    public float WingLength;
    public Bird(string name, byte age, string sound, float winglength) : base(name, age, sound)
    {
         WingLength = winglength;
    }
    public override void GetInfo()
    {
        base.GetInfo();
        Console.WriteLine($"Name:{Name},Age:{Age},Sound:{Sound},WingLenght:{WingLength}");
    }
}
