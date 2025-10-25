namespace Inheritance2.Models;
internal class Animal
{
    public string Name;
    public byte Age;
    public string Sound;
    public Animal(string name, byte age, string sound)
    {
        Name = name;
        Age = age;
        Sound = sound;
    }
    public  virtual void GetInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Sound: {Sound}");
    }
}

