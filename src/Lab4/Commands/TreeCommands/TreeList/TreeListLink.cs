using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList;

public class TreeListLink : CommandChainLinkBase
{
    private readonly TreeListCommandBuilder _builder;

    public TreeListLink(TreeListCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        IEnumerator<string> iterator = tokens.GetEnumerator();
        TreeListCommandBuilder builder = _builder.Reset();

        var tryParseOperationName = new OperationNameHandler("tree");
        if (tryParseOperationName.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        var tryParseOperationType = new OperationNameHandler("list");
        if (tryParseOperationType.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        var handlers = new TreeListDepthHandler(builder);

        return handlers.Handle(iterator);
    }
}