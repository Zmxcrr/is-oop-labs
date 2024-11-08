using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Extensions;

public static class RecipientFilterExtension
{
    public static IRecipient WithFilter(
        this IRecipient recipient,
        MessageImportance messageImportance)
    {
        return new RecipientImportanceFilter(recipient, messageImportance);
    }
}