namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileOutput;

public class ConsoleFileOutput : IFileOutput
{
    public void WriteLine(string? line)
    {
        Console.WriteLine(line);
    }
}