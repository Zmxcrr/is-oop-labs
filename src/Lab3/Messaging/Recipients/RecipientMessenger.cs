using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Models.Messengers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

public class RecipientMessenger : IRecipient
{
    private readonly IMessenger _messenger;

    public RecipientMessenger(IMessenger messenger)
    {
        _messenger = messenger;
    }

    public void ReceiveMessage(IMessage message)
    {
        _messenger.Print(message.Content);
    }
}