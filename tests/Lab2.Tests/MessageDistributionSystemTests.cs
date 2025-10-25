using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Archivers.Buffers;
using Itmo.ObjectOrientedProgramming.Lab2.Formators;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.NotificationSystem;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients.Logger;
using Itmo.ObjectOrientedProgramming.Lab2.Topics;
using Itmo.ObjectOrientedProgramming.Lab2.UserMessageStorages;
using Itmo.ObjectOrientedProgramming.Lab2.Users;
using Moq;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class MessageDistributionSystemTests
{
    public Message GetEmptyMessage(MessageImportance importance)
    {
        return new Message(new Header(string.Empty), new Body(string.Empty), importance);
    }

    [Fact]
    public void OneUnreadMessage()
    {
        // Arrange
        var user = new User();
        Message message = GetEmptyMessage(MessageImportance.Low);

        // Act
        user.ReceiveMessage(message);

        // Assert
        Assert.Contains(user.ShowMessages(), um => um.Message == message);
    }

    [Fact]
    public void OneMessageRead()
    {
        // Arrange
        var user = new User();
        Message message = GetEmptyMessage(MessageImportance.Low);

        user.ReceiveMessage(message);

        // Act
        user.MarkAsRead(user.ShowMessages().First().MessageId);

        // Assert
        Assert.Equal(0, user.ShowMessages().Count(um => um.Status == MessageStatus.Unread));
    }

    [Fact]
    public void TryingReadMessageTwice()
    {
        // Arrange
        var user = new User();
        user.ReceiveMessage(GetEmptyMessage(MessageImportance.Low));
        user.MarkAsRead(user.ShowMessages().First().MessageId);

        // Act & Assert
        Assert.Throws<ReadingMessageException>(() => user.MarkAsRead(user.ShowMessages().First().MessageId));
    }

    [Fact]
    public void TryingReadNonExistentMessage()
    {
        // Arrange
        var user = new User();
        user.ReceiveMessage(GetEmptyMessage(MessageImportance.Low));

        // Act & Assert
        Assert.Throws<MessageNotFoundException>(() => user.MarkAsRead(new MessageId(1)));
    }

    [Fact]
    public void CorrectFiltering()
    {
        // Arrange
        var mockRecipient = new Mock<IRecipient>();
        var messageFilter = new FilteredRecipient(mockRecipient.Object, MessageImportance.Medium);
        Message lowPriorityMessage = GetEmptyMessage(MessageImportance.Low);

        // Act
        messageFilter.ReceiveMessage(lowPriorityMessage);

        // Assert
        mockRecipient.Verify(x => x.ReceiveMessage(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public void LoggedRecipientShouldLogAndSendMessage()
    {
        // Arrange
        var mockRecipient = new Mock<IRecipient>();
        var mockLogger = new Mock<IMessageLogger>();
        var loggedRecipient = new LoggedRecipient(mockRecipient.Object, mockLogger.Object);
        Message testMessage = GetEmptyMessage(MessageImportance.Low);

        // Act
        loggedRecipient.ReceiveMessage(testMessage);

        // Assert
        mockRecipient.Verify(x => x.ReceiveMessage(testMessage), Times.Once);
        mockLogger.Verify(x => x.Log(testMessage), Times.Once);
    }

    [Fact]
    public void UserWithTwoRecipientsShouldReceiveMessageOnlyOnce()
    {
        // Arrange
        var mockUser = new Mock<IRecipient>();
        Message message = GetEmptyMessage(MessageImportance.Low);

        var filteredRecipient = new FilteredRecipient(mockUser.Object, MessageImportance.Medium);
        IRecipient directRecipient = mockUser.Object;

        // Act
        filteredRecipient.ReceiveMessage(message);
        directRecipient.ReceiveMessage(message);

        // Assert
        mockUser.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void FilteredRecipientShouldReceiveHighImportanceMessage()
    {
        // Arrange
        var mockUser = new Mock<IRecipient>();
        Message message = GetEmptyMessage(MessageImportance.High);

        var filteredRecipient = new FilteredRecipient(mockUser.Object, MessageImportance.High);

        // Act
        filteredRecipient.ReceiveMessage(message);

        // Assert
        mockUser.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void UserWithTwoRecipientsReceiveMessageOnlyOnceWhenOneRecipientFilters()
    {
        // Arrange
        var mockUser = new Mock<IRecipient>();
        Message message = GetEmptyMessage(MessageImportance.Low);

        var filteredRecipient = new FilteredRecipient(mockUser.Object, MessageImportance.Medium);
        IRecipient directRecipient = mockUser.Object;

        // Act
        filteredRecipient.ReceiveMessage(message);
        directRecipient.ReceiveMessage(message);

        // Assert
        mockUser.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void FormattingArchiverCallFormatterMethods()
    {
        // Arrange
        var mockFormatter = new Mock<IFormatter>();
        var archiver = new FormattingArchiver(mockFormatter.Object);
        Message message = GetEmptyMessage(MessageImportance.Low);

        // Act
        archiver.ArchiveMessage(message);

        // Assert
        mockFormatter.Verify(f => f.WriteHeader(message.Header), Times.Once);
        mockFormatter.Verify(f => f.WriteBody(message.Body), Times.Once);
    }

    [Fact]
    public void InMemoryArchiverCallBufferMethods()
    {
        // Arrange
        var mockBuffer = new Mock<IBuffer>();
        var archiver = new InMemoryArchiver(mockBuffer.Object);
        Message message = GetEmptyMessage(MessageImportance.Low);

        // Act
        archiver.ArchiveMessage(message);

        // Assert
        mockBuffer.Verify(b => b.SaveMessage(message), Times.Once);
    }

    [Fact]
    public void RecipientArchiverCallArchiverMethods()
    {
        // Arrange
        Message message = GetEmptyMessage(MessageImportance.Low);

        var mockArchiver = new Mock<IArchiver>();

        var recipientArchiver = new RecipientArchiver(mockArchiver.Object);

        // Act
        recipientArchiver.ReceiveMessage(message);

        // Assert
        mockArchiver.Verify(x => x.ArchiveMessage(message), Times.Once);
    }

    [Fact]
    public void SendMessageAddMessageToStorage()
    {
        // Arrange
        var mockStorage = new Mock<IUserMessageStorage>();
        var user = new User(mockStorage.Object);
        Message message = GetEmptyMessage(MessageImportance.Low);

        // Act
        user.ReceiveMessage(message);

        // Assert
        mockStorage.Verify(x => x.AddMessage(message), Times.Once);
    }

    [Fact]
    public void AddMessageStoreExactMessage()
    {
        // Arrange
        var storage = new UserMessageStorage();
        Message originalMessage = GetEmptyMessage(MessageImportance.Low);

        // Act
        storage.AddMessage(originalMessage);

        // Assert
        Assert.Contains(storage.ShowMessages(), um => um.Message == originalMessage);
    }

    [Fact]
    public void TopicSendMessageToRecipients()
    {
        // Arrange
        Message message = GetEmptyMessage(MessageImportance.Low);

        var mockRecipient0 = new Mock<IRecipient>();
        var mockRecipient1 = new Mock<IRecipient>();

        var topic = new Topic("topic", [mockRecipient0.Object, mockRecipient1.Object]);

        // Act
        topic.SendMessage(message);

        // Assert
        mockRecipient0.Verify(x => x.ReceiveMessage(message), Times.Once);
        mockRecipient0.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void TopicAddRecipients()
    {
        // Arrange
        Message message = GetEmptyMessage(MessageImportance.Low);

        var mockRecipient0 = new Mock<IRecipient>();
        var mockRecipient1 = new Mock<IRecipient>();

        IRecipient recipient0Obj = mockRecipient0.Object;
        IRecipient recipient1Obj = mockRecipient1.Object;

        var topic = new Topic("topic");

        // Act
        topic.AddRecipient(recipient0Obj);
        topic.AddRecipient(recipient1Obj);
        topic.SendMessage(message);

        // Assert
        Assert.Equal(2, topic.RecipientsCount);

        mockRecipient0.Verify(x => x.ReceiveMessage(message), Times.Once);
        mockRecipient1.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void TopicDeleteRecipients()
    {
        // Arrange
        Message message = GetEmptyMessage(MessageImportance.Low);

        var mockRecipient0 = new Mock<IRecipient>();
        var mockRecipient1 = new Mock<IRecipient>();

        IRecipient recipient0Obj = mockRecipient0.Object;
        IRecipient recipient1Obj = mockRecipient1.Object;

        var topic = new Topic("topic", [recipient0Obj, recipient1Obj]);

        // Act
        topic.RemoveRecipient(recipient0Obj);
        topic.SendMessage(message);

        // Assert
        Assert.Equal(1, topic.RecipientsCount);

        mockRecipient0.Verify(x => x.ReceiveMessage(message), Times.Never);
        mockRecipient1.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void RecipientGroupSendMessageToRecipients()
    {
        // Arrange
        Message message = GetEmptyMessage(MessageImportance.Low);

        var mockRecipient0 = new Mock<IRecipient>();
        var mockRecipient1 = new Mock<IRecipient>();

        var recipientGroup = new RecipientGroup([mockRecipient0.Object, mockRecipient1.Object]);

        // Act
        recipientGroup.ReceiveMessage(message);

        // Assert
        mockRecipient0.Verify(x => x.ReceiveMessage(message), Times.Once);
        mockRecipient0.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void RecipientGroupAddRecipients()
    {
        // Arrange
        Message message = GetEmptyMessage(MessageImportance.Low);

        var mockRecipient0 = new Mock<IRecipient>();
        var mockRecipient1 = new Mock<IRecipient>();

        IRecipient recipient0Obj = mockRecipient0.Object;
        IRecipient recipient1Obj = mockRecipient1.Object;

        var recipientGroup = new RecipientGroup();

        // Act
        recipientGroup.AddRecipient(recipient1Obj);
        recipientGroup.AddRecipient(recipient0Obj);
        recipientGroup.ReceiveMessage(message);

        // Assert
        Assert.Equal(2, recipientGroup.RecipientsCount);

        mockRecipient0.Verify(x => x.ReceiveMessage(message), Times.Once);
        mockRecipient1.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void RecipientGroupDeleteRecipients()
    {
        // Arrange
        Message message = GetEmptyMessage(MessageImportance.Low);

        var mockRecipient0 = new Mock<IRecipient>();
        var mockRecipient1 = new Mock<IRecipient>();

        IRecipient recipient0Obj = mockRecipient0.Object;
        IRecipient recipient1Obj = mockRecipient1.Object;

        var recipientGroup = new RecipientGroup([recipient0Obj, recipient1Obj]);

        // Act
        recipientGroup.RemoveRecipient(recipient0Obj);
        recipientGroup.ReceiveMessage(message);

        // Assert
        Assert.Equal(1, recipientGroup.RecipientsCount);

        mockRecipient0.Verify(x => x.ReceiveMessage(message), Times.Never);
        mockRecipient1.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void UserWithTwoRecipientsReceiveBothMessage()
    {
        // Arrange
        Message message = GetEmptyMessage(MessageImportance.Low);

        var user = new User();

        var recipient0 = new RecipientUser(user);
        var recipient1 = new RecipientUser(user);

        // Act
        var group = new RecipientGroup([recipient0, recipient1]);
        group.ReceiveMessage(message);

        // Assert
        Assert.Equal(2, user.ShowMessages().Count);
    }

    [Fact]
    public void WhenSuspiciousWordFoundTriggerNotification()
    {
        // Arrange
        var mockRecipient = new Mock<IRecipient>();
        var mockNotificationSystem = new Mock<INotificationSystem>();
        string[] suspiciousWords = ["confidential", "hack"];

        var notificationRecipient = new NotificationSystemRecipient(
            mockRecipient.Object,
            mockNotificationSystem.Object,
            suspiciousWords);

        var message = new Message(new Header("HACKING the system"), new Body("This is confidential information"), MessageImportance.High);

        // Act
        notificationRecipient.ReceiveMessage(message);

        // Assert
        mockNotificationSystem.Verify(x => x.Notify(), Times.Once);
        mockRecipient.Verify(x => x.ReceiveMessage(message), Times.Once);
    }

    [Fact]
    public void ReceiveMessage_WhenNoSuspiciousWords_ShouldNotTriggerNotification()
    {
        // Arrange
        var mockRecipient = new Mock<IRecipient>();
        var mockNotificationSystem = new Mock<INotificationSystem>();
        string[] suspiciousWords = ["confidential", "hack"];

        var alertRecipient = new NotificationSystemRecipient(
            mockRecipient.Object,
            mockNotificationSystem.Object,
            suspiciousWords);

        var message = new Message(new Header("Regular meeting"), new Body("Hello everyone"), MessageImportance.Medium);

        // Act
        alertRecipient.ReceiveMessage(message);

        // Assert
        mockNotificationSystem.Verify(x => x.Notify(), Times.Never);
        mockRecipient.Verify(x => x.ReceiveMessage(message), Times.Once);
    }
}