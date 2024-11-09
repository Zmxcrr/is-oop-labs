namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;

public abstract record MessageResult
{
    private MessageResult() { }

    public sealed record Success : MessageResult;

    public sealed record HasReaded : MessageResult;

    public sealed record MessageNotFound : MessageResult;
}