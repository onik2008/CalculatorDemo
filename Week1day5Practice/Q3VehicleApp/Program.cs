using System;

class Program
{
    public static void Main(string[] args)
    {
        VehicleRental vehicle = new VehicleRental();
        double cost;

        int choice = Convert.ToInt32(Console.ReadLine());

        if (choice == 1) 
        {
            int days = Convert.ToInt32(Console.ReadLine());
            int distance = Convert.ToInt32(Console.ReadLine());

            cost = vehicle.EstimateCost(days, distance);
            Console.WriteLine($"The estimated rental cost of the car is: ${cost}");
        }
        else if (choice == 2) 
        {
            int days = Convert.ToInt32(Console.ReadLine());
            int distance = Convert.ToInt32(Console.ReadLine());
            bool withDriver = Convert.ToBoolean(Console.ReadLine());

            cost = vehicle.EstimateCost(days, distance, withDriver);
            Console.WriteLine($"The estimated rental cost of the truck is: ${cost}");
        }
        else if (choice == 3) 
        {
            int days = Convert.ToInt32(Console.ReadLine());
            bool insurance = Convert.ToBoolean(Console.ReadLine());

            cost = vehicle.EstimateCost(days, insurance);
            Console.WriteLine($"The estimated rental cost of the bike is: ${cost}");
        }
    }
}
