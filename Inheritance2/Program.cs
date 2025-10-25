using Inheritance2.Models;

class Program
{
    static void Main()
    {
        Dog dog1 = new Dog("Bobik", 3, "Havhavhavhav", "Golden Retriever");
        Dog dog2 = new Dog("Baron", 5, "Wafwafwaf", "German Shepherd");


        Console.WriteLine("Enter cat1 color:");
        string cat1color = Console.ReadLine();
        Cat cat1 = new Cat("Mesi", 2, "Meow", cat1color);
        Console.WriteLine("Enter cat2 color:");
        string cat2color = Console.ReadLine();
        Cat cat2 = new Cat("Musi", 4, "Miyauu", cat2color);



        Console.WriteLine("Enter bird1 Polly wing lenght:");
        float bird1winglength = Convert.ToSingle(Console.ReadLine());
        Bird bird1 = new Bird("Polly", 1, "Cikcikcikcikk", bird1winglength);
        Console.WriteLine("Enter bird2 Possy wing lenght:");
        float bird2winglength = Convert.ToSingle(Console.ReadLine());
        Bird bird2 = new Bird("Possy", 2, "Tweeettweeett", bird2winglength);

        Animal[] animals = { dog1, dog2, cat1, cat2, bird1, bird2 };
        foreach (var animal in animals)
        {
            animal.GetInfo();
        }
    }
}