using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileCopy;

public class FileCopyLink : CommandChainLinkBase
{
    private readonly FileCopyCommandBuilder _builder;
    private ICommandPartHandler? _handlers;

    public FileCopyLink(FileCopyCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        IEnumerator<string> iterator = tokens.GetEnumerator();
        FileCopyCommandBuilder builder = _builder.Reset();

        _handlers = new OperationNameHandler("file")
            .SetNext(new OperationNameHandler("copy"))
            .SetNext(new PathHandler(builder))
            .SetNext(new DestinationPathHandler(builder));

        return _handlers.Handle(iterator);
    }
}