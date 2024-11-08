using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators;

public class RecipientImportanceFilter : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly MessageImportance _minimumImportanceValue;

    public RecipientImportanceFilter(IRecipient recipient, MessageImportance minimumImportanceValue)
    {
        _recipient = recipient;
        _minimumImportanceValue = minimumImportanceValue;
    }

    public void ReceiveMessage(IMessage message)
    {
        if (message.Importance >= _minimumImportanceValue)
            _recipient.ReceiveMessage(message);
    }
}