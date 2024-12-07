using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeGoto;

public class TreeGotoLink : CommandChainLinkBase
{
    private readonly TreeGotoCommandBuilder _builder;
    private ICommandPartHandler? _handlers;

    public TreeGotoLink(TreeGotoCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        IEnumerator<string> iterator = tokens.GetEnumerator();
        var builder = (TreeGotoCommandBuilder)_builder.Reset();

        _handlers = new OperationNameHandler("tree")
            .SetNext(new OperationNameHandler("goto"))
            .SetNext(new PathHandler(builder));

        return _handlers.Handle(iterator);
    }
}