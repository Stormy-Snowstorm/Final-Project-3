using System;
using System.IO;
using System.Collections.Generic;
public static class FileProcessor{
    public static void ProcessHashFile(string filePath){
        string hash_File = "hash_code.txt";
        string recoverFile = "hash_code_recover.txt";
        if(new FileInfo(hash_File).Length == 0){
            if (File.Exists(recoverFile)){
                File.Copy(recoverFile, hash_File, true);
                Console.WriteLine("Файл восстановлен из резервной копии.");
            }
            else{
                Console.WriteLine("Ошибка: файл hash_code_recover.txt не найден.");
                return;
            }
        }
        string[] lines = File.ReadAllLines(hash_File);
        int lineCount = lines.Length;

        Random random = new Random();
        int n = random.Next(0, lineCount);

        string targetLine = lines[n];
        Console.WriteLine(targetLine);

        List<string> remainingLines = new List<string>();
        for (int i = 0; i < lineCount; i++){
            if (i != n){
                remainingLines.Add(lines[i]);
            }
        }
        File.WriteAllLines(hash_File, remainingLines);
    }
}
