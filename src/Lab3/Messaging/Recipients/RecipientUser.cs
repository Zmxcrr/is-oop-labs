using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Models;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

public class RecipientUser : IRecipient
{
    private readonly User _user;

    public RecipientUser(User user)
    {
        _user = user;
    }

    public void ReceiveMessage(IMessage message)
    {
        _user.AddMessage(new UserMessage(message));
    }
}