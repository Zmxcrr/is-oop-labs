using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

public interface IRecipient
{
    void ReceiveMessage(IMessage message);
}