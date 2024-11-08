using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Messages;
using Itmo.ObjectOrientedProgramming.Lab3.Messaging.Recipients;
using Itmo.ObjectOrientedProgramming.Lab3.Models;
using Xunit;

namespace Lab3.Tests;

public class ReadingMessagesTests
{
    private readonly Message _message;
    private readonly User _user;
    private readonly Topic _topic;

    public ReadingMessagesTests()
    {
        _user = new User("TestUser");
        var recipient = new RecipientUser(_user);
        _message = new Message()
        {
            Title = "TestTitle",
            Content = "TestContent",
            Importance = MessageImportance.Min,
        };
        _topic = new Topic(recipient, "TestTopic");
    }

    [Fact]
    public void NewMessage_WhenReceivedByUser_ShouldHaveUnreadStatus()
    {
        const bool expectedStatus = false;

        _topic.SendMessage(_message);
        bool status = _user.IsMessageRead(_message.Id);

        Assert.Equal(expectedStatus, status);
    }

    [Fact]
    public void UnreadMessage_WhenMarkedAsRead_ShouldUpdateStatus()
    {
        var expectedResult = new MessageResult.Success();
        _topic.SendMessage(_message);

        MessageResult result = _user.ReadMessage(_message.Id);

        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void ReadMessage_WhenMarkedAsReadAgain_ShouldMakeError()
    {
        var expectedResult = new MessageResult.HasReaded();
        _topic.SendMessage(_message);
        _user.ReadMessage(_message.Id);

        MessageResult result = _user.ReadMessage(_message.Id);

        Assert.Equal(expectedResult, result);
    }
}