using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formators;

public interface IFormatter
{
    void WriteHeader(Header header);

    void WriteBody(Body body);
}