using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeGoto;

public class TreeGotoLink : CommandChainLinkBase
{
    private readonly TreeGotoCommandBuilder _builder;

    public TreeGotoLink(TreeGotoCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        IEnumerator<string> iterator = tokens.GetEnumerator();

        if (!(iterator.MoveNext() && iterator.Current.Equals("tree", StringComparison.OrdinalIgnoreCase)))
            return base.Handle(tokens);

        if (!iterator.MoveNext() || !iterator.Current.Equals("goto", StringComparison.OrdinalIgnoreCase))
            return base.Handle(tokens);

        if (!iterator.MoveNext())
            return new CommandParseResult.WrongSyntax("Specified path required");

        var builder = (TreeGotoCommandBuilder)_builder.Reset();
        builder.SetPathToFile(iterator.Current);

        while (iterator.MoveNext())
        {
            return new CommandParseResult.WrongSyntax($"Unsupported token {iterator.Current}");
        }

        return builder.Build() switch
        {
            CommandBuildResult.Success success => new CommandParseResult.Success(success.Command),
            CommandBuildResult.Fail fail => new CommandParseResult.WrongSyntax(fail.ErrorMessage),
            _ => throw new ArgumentException("Unexpected case"),
        };
    }
}