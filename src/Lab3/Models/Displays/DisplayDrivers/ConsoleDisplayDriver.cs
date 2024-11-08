namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Displays.DisplayDrivers;

public class ConsoleDisplayDriver : IDisplayDriver
{
    public void ClearOutput() => Console.Clear();

    public virtual void Write(string text)
    {
        Console.WriteLine(text);
    }
}