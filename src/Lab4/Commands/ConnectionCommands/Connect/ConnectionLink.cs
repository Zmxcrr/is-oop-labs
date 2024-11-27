using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Connect;

public class ConnectionLink : CommandChainLinkBase
{
    private readonly ConnectCommandBuilder _builder;

    public ConnectionLink(ConnectCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();

        if (!iterator.MoveNext() || !iterator.Current.Equals("connect", StringComparison.OrdinalIgnoreCase))
            return base.Handle(tokens);

        if (!iterator.MoveNext())
            return new CommandParseResult.WrongSyntax("Path required");

        ConnectCommandBuilder builder = _builder.Reset();
        string path = iterator.Current;
        builder.SetPathToFile(path);
        while (iterator.MoveNext())
        {
            string flag = iterator.Current;
            if (flag.Equals("-m", StringComparison.OrdinalIgnoreCase))
            {
                if (!iterator.MoveNext())
                    return new CommandParseResult.WrongSyntax("Specified connection mode required");

                builder.SetConnectionMode(iterator.Current);
            }
            else
            {
                return new CommandParseResult.WrongSyntax($"Unknown flag {flag}");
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