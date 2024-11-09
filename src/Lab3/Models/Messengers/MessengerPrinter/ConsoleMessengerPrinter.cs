namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Messengers.Printer;

public class ConsoleMessengerPrinter : IMessengerPrinter
{
    public void Print(string text)
    {
        Console.WriteLine(text);
    }
}