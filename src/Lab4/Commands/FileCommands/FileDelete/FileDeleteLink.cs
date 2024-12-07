using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileDelete;

public class FileDeleteLink : CommandChainLinkBase
{
    private readonly FileDeleteCommandBuilder _builder;
    private ICommandPartHandler? _handlers;

    public FileDeleteLink(FileDeleteCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();
        var builder = (FileDeleteCommandBuilder)_builder.Reset();

        _handlers = new OperationNameHandler("file")
            .SetNext(new OperationNameHandler("delete"))
            .SetNext(new PathHandler(builder));

        return _handlers.Handle(iterator);
    }
}