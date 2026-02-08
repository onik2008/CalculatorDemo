// using System;
// using System.IO;
// class BinaryWriteExample
// {
//     public static void Main(string[] args)
//     {
//         string filePath = "employee.dat";
//         using (FileStream fs = new FileStream(filePath, FileMode.Create))
//         using (BinaryWriter writer = new BinaryWriter(fs))
//         {
//             writer.Write(101);
//             writer.Write("Aman");
//             writer.Write(45000.75);
//             writer.Write(true);
//         }
//         Console.WriteLine("Binary file written successfully.");


//     }
// }