namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;

public interface IMessage
{
    public Guid Id { get; }

    string Title { get; init; }

    string Content { get; init; }

    MessageImportance Importance { get; init; }
}