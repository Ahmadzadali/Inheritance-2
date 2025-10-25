namespace Inheritance2.Models;

internal class Bird: Animal
{
    public float WingLength;
    public Bird(string name, byte age, string sound, float winglength) : base(name, age, sound)
    {
        while ( winglength <= 0) 
        {
            Console.WriteLine("Wing length must be greater than 0. Please enter again:");
            winglength = Convert.ToSingle(Console.ReadLine());
            
        }
        WingLength = winglength;
    }
    
    public override void GetInfo()
    {
        Console.WriteLine($"Name:{Name},Age:{Age},Sound:{Sound},WingLenght:{WingLength}");
    }
}
