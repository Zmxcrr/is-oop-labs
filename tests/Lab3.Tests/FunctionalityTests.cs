using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Decorators.Filters;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Extensions;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;
using Itmo.ObjectOrientedProgramming.Lab3.Models;
using Itmo.ObjectOrientedProgramming.Lab3.Models.Loggers;
using Itmo.ObjectOrientedProgramming.Lab3.Models.Messengers;
using Itmo.ObjectOrientedProgramming.Lab3.Models.Messengers.Printer;
using NSubstitute;
using Xunit;

namespace Lab3.Tests;

public class FunctionalityTests
{
    [Fact]
    public void MessageBelowImportanceFilter_ShouldNotBeDelivered()
    {
        IMessageFilter messageFilter = Substitute.For<IMessageFilter>();
        IRecipient? recipient = Substitute.For<IRecipient>();
        IRecipient recipientFilter = recipient.WithFilter(messageFilter);
        var topic = new Topic(recipientFilter, "TestTopic");

        var message = new Message()
        {
            Title = "TestTitle",
            Content = "TestContent",
            Importance = MessageImportance.Min,
        };

        topic.SendMessage(message);

        recipient.DidNotReceive().ReceiveMessage(message);
    }

    [Fact]
    public void RecipientWithLoggingEnabled_ShouldCreateLog()
    {
        var user = new User("TestUser");
        IRecipient recipient = new RecipientUser(user);
        ILogger? logger = Substitute.For<ILogger>();
        IRecipient recipientLogger = recipient.WithLogger(logger);
        var topic = new Topic(recipientLogger, "TestTopic");

        var message = new Message()
        {
            Title = "TestTitle",
            Content = "TestContent",
            Importance = MessageImportance.Min,
        };

        topic.SendMessage(message);

        logger.Received().Log(Arg.Any<string>());
    }

    [Fact]
    public void MessengerRecipient_WhenReceivingMessage_ShouldWriteMessage()
    {
        IMessengerPrinter? printer = Substitute.For<IMessengerPrinter>();
        var messenger = new Messenger(printer);
        IRecipient recipient = new RecipientMessenger(messenger);
        var topic = new Topic(recipient, "TestTopic");

        var message1 = new Message()
        {
            Title = "TestTitle1",
            Content = "TestContent1",
            Importance = MessageImportance.Min,
        };
        var message2 = new Message()
        {
            Title = "TestTitle2",
            Content = "TestContent2",
            Importance = MessageImportance.Max,
        };

        topic.SendMessage(message1);
        topic.SendMessage(message2);

        string expectedOutput1 = $"[Messenger]: {message1.Content})";
        string expectedOutput2 = $"[Messenger]: {message2.Content})";

        printer.Received(1).Print(expectedOutput1);
        printer.Received(1).Print(expectedOutput2);
    }

    [Fact]
    public void UserWithFilteredAndUnfilteredRecipients_WhenReceivingLowImportanceMessage_ShouldReceiveOnce()
    {
        var user = new User("TestUser");
        IMessageFilter messageFilter = Substitute.For<IMessageFilter>();
        var recipient = new RecipientUser(user);
        IRecipient recipientWithFilter = new RecipientUser(user).WithFilter(messageFilter);

        var message = new Message()
        {
            Title = "TestTitle",
            Content = "TestContent",
            Importance = MessageImportance.Min,
        };

        recipientWithFilter.ReceiveMessage(message);
        MessageResult messageResultForRecepientWithFilter = user.ReadMessage(message.Id);
        Assert.IsType<MessageResult.MessageNotFound>(messageResultForRecepientWithFilter);

        recipient.ReceiveMessage(message);

        MessageResult messageResultForRecepientWithoutFilter = user.ReadMessage(message.Id);
        Assert.IsType<MessageResult.Success>(messageResultForRecepientWithoutFilter);
    }
}