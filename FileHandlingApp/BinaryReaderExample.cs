// using System;
// using System.IO;
// using System.Reflection.Metadata;
// class BinaryReaderExample
// {
//     public static void Main(string[] args)
//     {
//         string filePath = "employee.dat";
//         using(FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
//         using (BinaryReader reader = new BinaryReader(fs))
//         {
//             int id = reader.ReadInt32();
//             string name = reader.ReadString();
//             double salary = reader.ReadDouble ();
//             bool isActive = reader.ReadBoolean();

//             Console.WriteLine($"ID: {id}");
//             Console.WriteLine($"Name: {name}");
//             Console.WriteLine($"salary: {salary}");
//             Console.WriteLine($"Active: {isActive}");
//         }

//     }
// }