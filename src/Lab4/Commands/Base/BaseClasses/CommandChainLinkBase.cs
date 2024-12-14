using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;

public abstract class CommandChainLinkBase : ICommandChainLink
{
    private ICommandChainLink? _next;

    public ICommandChainLink SetNext(ICommandChainLink nextLink)
    {
        if (_next is null)
            _next = nextLink;
        else
            _next.SetNext(nextLink);
        return this;
    }

    public virtual CommandParseResult Handle(IEnumerable<string> tokens)
    {
        return _next is null ? new CommandParseResult.UnknownCommand() : _next.Handle(tokens);
    }
}