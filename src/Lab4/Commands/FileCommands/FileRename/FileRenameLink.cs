using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileRename;

public class FileRenameLink : CommandChainLinkBase
{
    private readonly FileRenameCommandBuilder _builder;
    private ICommandPartHandler? _handlers;

    public FileRenameLink(FileRenameCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        IEnumerator<string> iterator = tokens.GetEnumerator();
        FileRenameCommandBuilder builder = _builder.Reset();

        _handlers = new OperationNameHandler("File")
            .SetNext(new OperationNameHandler("rename"))
            .SetNext(new PathHandler(builder))
            .SetNext(new FileNameHandler(builder));

        return _handlers.Handle(iterator);
    }
}