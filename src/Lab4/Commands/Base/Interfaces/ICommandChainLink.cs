using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;

public interface ICommandChainLink
{
    ICommandChainLink SetNext(ICommandChainLink nextLink);

    CommandParseResult Handle(IEnumerable<string> tokens);
}