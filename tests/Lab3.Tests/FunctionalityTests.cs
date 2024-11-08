using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Extensions;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;
using Itmo.ObjectOrientedProgramming.Lab3.Models;
using Itmo.ObjectOrientedProgramming.Lab3.Models.Displays.DisplayDrivers;
using Itmo.ObjectOrientedProgramming.Lab3.Models.Loggers;
using Itmo.ObjectOrientedProgramming.Lab3.Models.Messengers;
using NSubstitute;
using Xunit;

namespace Lab3.Tests;

public class FunctionalityTests
{
    [Fact]
    public void MessageBelowImportanceFilter_ShouldNotBeDelivered()
    {
        const MessageImportance recipientSeverityLevel = MessageImportance.Avg;
        IRecipient? recipient = Substitute.For<IRecipient>();
        IRecipient recipientFilter = recipient.WithFilter(recipientSeverityLevel);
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
        IDisplayDriver? driver = Substitute.For<IDisplayDriver>();
        var messenger = new Messenger(driver);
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

        driver.Received(1).Write(expectedOutput1);
        driver.Received(1).Write(expectedOutput2);
    }
}