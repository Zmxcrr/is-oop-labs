using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators.Filters;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Extensions;

public static class RecipientFilterExtension
{
    public static IRecipient WithFilter(
        this IRecipient recipient,
        IMessageFilter messageFilter)
    {
        return new RecipientFilter(recipient, messageFilter);
    }
}