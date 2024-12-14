using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public interface ICommandPartHandler
{
    ICommandPartHandler SetNext(ICommandPartHandler nextHandler);

    CommandParseResult Handle(IEnumerator<string> iterator);
}