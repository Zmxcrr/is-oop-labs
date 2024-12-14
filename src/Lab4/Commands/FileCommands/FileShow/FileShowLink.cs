using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileShow;

public class FileShowLink : CommandChainLinkBase
{
    private readonly FileShowCommandBuilder _builder;

    public FileShowLink(FileShowCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();
        FileShowCommandBuilder builder = _builder.Reset();

        var tryParseOperationName = new OperationNameHandler("file");
        if (tryParseOperationName.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        var tryParseOperationType = new OperationNameHandler("show");
        if (tryParseOperationType.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        ICommandPartHandler handlers = new PathHandler(builder)
            .SetNext(new FileShowModeHandler(builder));

        return handlers.Handle(iterator);
    }
}