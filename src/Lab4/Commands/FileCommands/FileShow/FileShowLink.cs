using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileShow;

public class FileShowLink : CommandChainLinkBase
{
    private readonly FileShowCommandBuilder _builder;
    private ICommandPartHandler? _handlers;

    public FileShowLink(FileShowCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        IEnumerator<string> iterator = tokens.GetEnumerator();
        FileShowCommandBuilder builder = _builder.Reset();

        _handlers = new OperationNameHandler("file")
            .SetNext(new OperationNameHandler("show"))
            .SetNext(new PathHandler(builder))
            .SetNext(new FileShowModeHandler(builder));

        return _handlers.Handle(iterator);
    }
}