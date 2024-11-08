using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Models.Displays;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

public class RecipientDisplay : IRecipient
{
    private readonly IDisplay _display;

    public RecipientDisplay(IDisplay display)
    {
        _display = display;
    }

    public void ReceiveMessage(IMessage message)
    {
        _display.Print(message.Content);
    }
}