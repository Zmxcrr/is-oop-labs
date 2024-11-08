using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators.Filters;

public class ImportanceMessageFilter : IMessageFilter
{
    private readonly MessageImportance _importanceCondition;

    public ImportanceMessageFilter(MessageImportance importance)
    {
        _importanceCondition = importance;
    }

    public bool IsFulfillsCondition(IMessage message)
    {
        if (message.Importance >= _importanceCondition)
        {
            return true;
        }

        return false;
    }
}