namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;

public class ReadableMessage
{
    private readonly IMessage _message;

    public MessageStatus Status { get; private set; }

    public Guid Id => _message.Id;

    public string Title => _message.Title;

    public string Content => _message.Content;

    public MessageImportance Importance => _message.Importance;

    public ReadableMessage(IMessage message)
    {
        _message = message;
        Status = MessageStatus.Unread;
    }

    public void Read()
    {
        Status = MessageStatus.Read;
    }
}