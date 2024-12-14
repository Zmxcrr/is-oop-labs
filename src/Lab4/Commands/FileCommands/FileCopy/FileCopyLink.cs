using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileCopy;

public class FileCopyLink : CommandChainLinkBase
{
    private readonly FileCopyCommandBuilder _builder;

    public FileCopyLink(FileCopyCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();
        FileCopyCommandBuilder builder = _builder.Reset();

        var tryParseOperationName = new OperationNameHandler("file");
        if (tryParseOperationName.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        var tryParseOperationType = new OperationNameHandler("copy");
        if (tryParseOperationType.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        ICommandPartHandler handlers = new PathHandler(builder)
            .SetNext(new DestinationCopyPathHandler(builder));

        return handlers.Handle(iterator);
    }
}