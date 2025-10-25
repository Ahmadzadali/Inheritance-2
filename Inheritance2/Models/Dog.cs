namespace Inheritance2.Models;
internal class Dog : Animal
{
    public string Breed;
    public Dog(string name ,byte age,string sound,string breed) : base(name, age, sound)
    {
        Breed = breed;
    }  
    public   override void GetInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Sound: {Sound}, Breed: {Breed}");
    }
}
