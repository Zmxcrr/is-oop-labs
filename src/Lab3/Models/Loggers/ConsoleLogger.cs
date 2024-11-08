namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Loggers;

public class ConsoleLogger : ILogger
{
    public void Log(string logMessage)
    {
        Console.WriteLine(logMessage);
    }
}