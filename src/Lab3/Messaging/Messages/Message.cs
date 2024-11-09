namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;

public record Message : IMessage
{
    public Guid Id { get; }

    public required string Title { get; init; }

    public required string Content { get; init; }

    public required MessageImportance Importance { get; init; }

    public Message()
    {
        Id = Guid.NewGuid();
    }
}
