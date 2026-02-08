using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
class FileInfoDemo
{
    public static void Main(string[] args)
    {
        // string path = @"MyTestFile1.txt";
        // FileInfo f1 = new FileInfo(path);
        // File.Create(path);
        // {
        //     Console.WriteLine("File has been created");
        // }


        // FileInfo f1 = new FileInfo(@"MyTestFileCreateTxt2.txt");
        // StreamWriter str = f1.CreateText();
        // str.WriteLine("Hello")
        // Console.WriteLine("File has been created with text");
        // str.Close();

        // FileInfo f10 = new FileInfo(@"MyTestFileCreateTxt2.txt");
        // f10.Delete();

        // string path1 = @"MyTextFile7.txt";
        // string path2 = @"NewFile.txt";
        // FileInfo f11 = new FileInfo(path1);
        // FileInfo f12 = new FileInfo(path2);
        // f11.CopyTo(path2);
        // Console.WriteLine($"{path1} was copy to {path2} ");

        // string path1 = @"MyTextFile7.txt";
        // string path2 = @"NewFile.txt";
        // FileInfo f11 = new FileInfo(path1);
        // FileInfo f12 = new FileInfo(path2);
        // f11.MoveTo(path2);
        // Console.WriteLine($"{path1} was copied to {path2} ");


        // FileInfo f13 = new FileInfo(@"newFile1.txt");
        // StreamWriter sw13 = f13.AppendText();
        // sw13.WriteLine("this");
        // sw13.WriteLine("this11111111");
        // sw13.WriteLine("thisss11111123r31e24");
        // Console.WriteLine("File has been appended");
        // sw13.Close();


        // FileInfo f14 = new FileInfo("newFile1.txt");
        // StreamReader sr14 = f14.OpenText();
        // string s = "";
        // while((s = sr14.ReadLine())!= null)
        // {
        //     Console.WriteLine(s);
        // }
        

        // FileInfo f15 = new FileInfo("newFile1.txt");
        // Console.WriteLine($"File name is : {f15.Name}");
        // Console.WriteLine($"File creation time is {f15.CreationTime.ToLongTimeString()}");
        // Console.WriteLine($"File Last Access Time is {f15.LastAccessTime.ToLongDateString()}");
        // Console.WriteLine($"File Length is : {f15.Length} Bytes");
        // Console.WriteLine($"File extension is : {f15.Extension}");
        // Console.WriteLine($"File exists is : {f15.Exists}");
 
        FileStream stream = new FileStream
        
    }
}
class Student
{
    int rollNo;
    string Name;
    public Student(int rollNo, string name)
    {
        this.rollNo = rollNo;
        this.Name =name;
    }
    

}
