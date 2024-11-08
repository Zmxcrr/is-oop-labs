using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

public class RecipientGroup : IRecipient
{
    private readonly List<IRecipient> _recipients;

    public RecipientGroup(IReadOnlyCollection<IRecipient> recipients)
    {
        _recipients = recipients.ToList();
    }

    public void AddRecipient(IRecipient recipient)
    {
        _recipients.Add(recipient);
    }

    public void ReceiveMessage(IMessage message)
    {
        foreach (IRecipient recipient in _recipients)
        {
            recipient.ReceiveMessage(message);
        }
    }
}