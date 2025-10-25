using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Users;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class RecipientUser(User user) : IRecipient
{
    public void ReceiveMessage(Message message)
    {
        user.ReceiveMessage(message);
    }
}