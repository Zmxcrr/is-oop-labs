using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileRename;

public class FileRenameLink : CommandChainLinkBase
{
    private readonly FileRenameCommandBuilder _builder;

    public FileRenameLink(FileRenameCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();
        FileRenameCommandBuilder builder = _builder.Reset();

        var tryParseOperationName = new OperationNameHandler("file");
        if (tryParseOperationName.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        var tryParseOperationType = new OperationNameHandler("rename");
        if (tryParseOperationType.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        ICommandPartHandler handlers = new PathHandler(builder)
            .SetNext(new FileNameHandler(builder));

        return handlers.Handle(iterator);
    }
}