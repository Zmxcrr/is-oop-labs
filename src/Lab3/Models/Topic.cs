using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models;

public class Topic
{
    private readonly IRecipient _recipient;

    public string Name { get; }

    public Topic(IRecipient recipient, string name)
    {
        _recipient = recipient;
        Name = name;
    }

    public void SendMessage(Message message)
    {
        _recipient.ReceiveMessage(message);
    }
}