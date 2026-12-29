using System;
namespace DotNetApi;

public class DirectoryandFilesApp
{
    public const bool PRINT_FILES_CONTENT = false;
    public static void Main(string[] args)
    {
        string? baseFolder = Directory.GetCurrentDirectory() + "\\src";
        if (!Directory.Exists(baseFolder))
        {
            Console.Write("Directory: ");
            baseFolder = Console.ReadLine();
        }
        Console.WriteLine($"Course Folder: {baseFolder}");
        DirectoryInfo dir = new DirectoryInfo(baseFolder);
        PrintDirectoryContents(dir, 0);
    }

    private static void PrintDirectoryContents(DirectoryInfo dir, int indentLevel)
    {
        if(dir.Name == "bin" || dir.Name == "obj")
        {
            return;
        }

        string indent  = new string(' ', indentLevel * 2);
        try
        {
            Console.WriteLine($"{indent} [DIR]: {dir.Name}");
            foreach(var file in dir.GetFiles("*.cs"))
            {
                Console.WriteLine($"{indent}    [FILE]: {file.Name}");
                if (PRINT_FILES_CONTENT)
                {
                    Console.WriteLine(File.ReadAllText(file.Name));
                }
            }
            foreach(var subDir in dir.GetDirectories())
            {
                PrintDirectoryContents(subDir, indentLevel + 1);
            }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine(indent + " Access denied.");
        }
    }
}