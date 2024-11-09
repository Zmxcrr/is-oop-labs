using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators.Filters;

public interface IMessageFilter
{
    bool IsFulfillsCondition(IMessage message);
}