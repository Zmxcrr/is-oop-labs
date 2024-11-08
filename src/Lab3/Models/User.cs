using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models;

public class User
{
    private readonly List<UserMessage> _messages;

    public User(string name)
    {
        Name = name;
        _messages = new List<UserMessage>();
    }

    public string Name { get; }

    public void AddMessage(IMessage message)
    {
        _messages.Add(new UserMessage(message));
    }

    public bool IsMessageRead(Guid messageId)
    {
        UserMessage? message = FindMessage(messageId);
        if (message is null)
        {
            return false;
        }

        return message.Status is MessageStatus.Read;
    }

    public MessageResult ReadMessage(Guid messageId)
    {
        UserMessage? message = FindMessage(messageId);
        if (message is null)
        {
            return new MessageResult.MessageNotFound();
        }

        if (message.Status is MessageStatus.Read)
        {
            return new MessageResult.HasReaded();
        }

        message.Read();
        return new MessageResult.Success();
    }

    private UserMessage? FindMessage(Guid messageId)
    {
        return _messages.Find(mes => mes.Id == messageId);
    }
}