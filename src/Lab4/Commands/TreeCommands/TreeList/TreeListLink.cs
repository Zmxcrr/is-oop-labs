using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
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

        if (!iterator.MoveNext() || !iterator.Current.Equals("tree", StringComparison.OrdinalIgnoreCase))
            return base.Handle(tokens);

        if (!iterator.MoveNext() || !iterator.Current.Equals("list", StringComparison.OrdinalIgnoreCase))
            return base.Handle(tokens);

        TreeListCommandBuilder builder = _builder.Reset();
        while (iterator.MoveNext())
        {
            string flag = iterator.Current;
            if (flag.Equals("-d", StringComparison.OrdinalIgnoreCase))
            {
                if (!iterator.MoveNext())
                    return new CommandParseResult.WrongSyntax($"Flag {flag} parameter missing");

                if (int.TryParse(iterator.Current, out int value))
                    builder.SetDepth(value);
                else
                    return new CommandParseResult.WrongSyntax($"Integer value expected as {flag} parameter");
            }
        }

        return builder.Build() switch
        {
            CommandBuildResult.Success success => new CommandParseResult.Success(success.Command),
            CommandBuildResult.Fail fail => new CommandParseResult.WrongSyntax(fail.ErrorMessage),
            _ => throw new ArgumentException("Unexpected case"),
        };
    }
}