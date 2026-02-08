using System;
namespace AnimalApp
{
    class Program
    {
        public static void Main(string[] args)
        {
            int count = 0;
            while(true){
            count = Convert.ToInt32(Console.ReadLine());
            if(count > 0) break;
            else
                Console.WriteLine("Please enter a valid positive integer");
            }
            Animal animal = new Animal();
            Animal dog = new Dog();
            Animal cat = new Cat();

            Console.WriteLine("Sounds of the Animal in the Array:");
            for(int i=0; i<count; i++)
            {
                string s = (Console.ReadLine()).ToLower();
                if(s == "animal")
                {
                    animal.MakeSound();
                }
                else if(s == "dog")
                {
                    dog.MakeSound();
                }
                else if (s == "cat")
                {
                    cat.MakeSound();
                }
            }
        }

    }
}