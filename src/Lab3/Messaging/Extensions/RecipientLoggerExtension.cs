using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;
using Itmo.ObjectOrientedProgramming.Lab3.Models.Loggers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Messaging.Extensions;

public static class RecipientLoggerExtension
{
    public static IRecipient WithLogger(
        this IRecipient recipient,
        ILogger logger)
    {
        return new RecipientMessageLogger(recipient, logger);
    }
}