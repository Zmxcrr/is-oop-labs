using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators.Filters;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators;

public class RecipientFilter : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly IMessageFilter _messageFilter;

    public RecipientFilter(IRecipient recipient, IMessageFilter messageFilter)
    {
        _recipient = recipient;
        _messageFilter = messageFilter;
    }

    public void ReceiveMessage(IMessage message)
    {
        if (_messageFilter.IsFulfillsCondition(message))
            _recipient.ReceiveMessage(message);
    }
}