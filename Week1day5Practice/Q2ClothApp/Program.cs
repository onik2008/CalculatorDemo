using System;
class Program
{
    static void Main(string[] args)
    {
        int menId = Convert.ToInt32(Console.ReadLine());
        int menSize = Convert.ToInt32(Console.ReadLine());

        int womenId = Convert.ToInt32(Console.ReadLine());
        int womenSize = Convert.ToInt32(Console.ReadLine());
        string material = Console.ReadLine();

        int kidId = Convert.ToInt32(Console.ReadLine());
        int kidSize = Convert.ToInt32(Console.ReadLine());

        Men men = new Men(menId, menSize);
        Women women = new Women(womenId, womenSize, material);
        Kids kids = new Kids(kidId, kidSize);

        men.DisplayInfo();
        women.DisplayInfo();
        kids.DisplayInfo();
    }
}
