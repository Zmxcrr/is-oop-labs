using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList;

public class TreeListLink : CommandChainLinkBase
{
    private readonly TreeListCommandBuilder _builder;
    private ICommandPartHandler? _handlers;

    public TreeListLink(TreeListCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        IEnumerator<string> iterator = tokens.GetEnumerator();
        TreeListCommandBuilder builder = _builder.Reset();

        _handlers = new OperationNameHandler("tree")
            .SetNext(new OperationNameHandler("goto"))
            .SetNext(new TreeListDepthHandler(builder));

        return _handlers.Handle(iterator);
    }
}