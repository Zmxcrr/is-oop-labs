using Itmo.ObjectOrientedProgramming.Lab3.Models.Messengers.Printer;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models.Messengers;

public class Messenger : IMessenger
{
    private readonly IMessengerPrinter _printer;

    public Messenger(IMessengerPrinter printer)
    {
        _printer = printer;
    }

    public void Print(string text)
    {
        _printer.Print($"[Messenger]: {text})");
    }
}