using System;
class Program{
    static void Main(string[] args){
        string filePath = "hash_code.txt";
        FileProcessor.ProcessHashFile(filePath);
        Console.ReadKey();
    }
}
