using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileDelete;

public class FileDeleteLink : CommandChainLinkBase
{
    private readonly FileDeleteCommandBuilder _builder;

    public FileDeleteLink(FileDeleteCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();
        var builder = (FileDeleteCommandBuilder)_builder.Reset();

        var tryParseOperationName = new OperationNameHandler("file");
        if (tryParseOperationName.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        var tryParseOperationType = new OperationNameHandler("delete");
        if (tryParseOperationType.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        var handlers = new PathHandler(builder);

        return handlers.Handle(iterator);
    }
}