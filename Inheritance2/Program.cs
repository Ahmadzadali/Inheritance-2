using Inheritance2.Models;

class Program
{
    static void Main()
    {
        Dog dog1 = new Dog("Bobik", 3, "Havhavhavhav", "Golden Retriever");
        Dog dog2 = new Dog("Baron", 5, "Wafwafwaf", "German Shepherd");
        Cat cat1 = new Cat("Mesi", 2, "Meow", "Pink");
        Cat cat2 = new Cat("Musi", 4, "Miyauu", "Black");
        Bird bird1 = new Bird("Poppy", 1, "Cikcikcik", 18.45f);
        Bird bird2 = new Bird("Polly", 3, "Ciikcikcikk", 10.5f);
        Animal[] animals = { dog1, dog2, cat1, cat2, bird1, bird2 };
        foreach (var animal in animals)
        {
            animal.GetInfo();
        }
    }
}