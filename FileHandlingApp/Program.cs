// using System;
// using System.IO;

// class FileDemo
// {
//     public void ReadTextData()
//     {
//         using (FileStream fileStream = new FileStream("Test.txt", FileMode.Open, FileAccess.Read))
//         using (StreamReader streamReader = new StreamReader(fileStream))
//         {
//             streamReader.BaseStream.Seek(0, SeekOrigin.Begin);
//             string str = streamReader.ReadLine();

//             while (str != null)
//             {
//                 Console.WriteLine(str);
//                 str = streamReader.ReadLine();
//             }
//         }

//         Console.ReadLine();
//     }

//     static void Main(string[] args)
//     {
//         FileDemo demo = new FileDemo();
//         demo.ReadTextData();
//     }
// }