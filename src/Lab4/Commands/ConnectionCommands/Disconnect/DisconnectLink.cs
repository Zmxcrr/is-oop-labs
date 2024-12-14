using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Disconnect;

public class DisconnectLink : CommandChainLinkBase
{
    private readonly DisconnectCommandBuilder _builder;

    public DisconnectLink(DisconnectCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();

        if (!iterator.MoveNext() || !iterator.Current.Equals("disconnect", StringComparison.OrdinalIgnoreCase))
            return base.Handle(tokens);

        return _builder.Build() switch
        {
            CommandBuildResult.Success success => new CommandParseResult.Success(success.Command),
            CommandBuildResult.Fail fail => new CommandParseResult.WrongSyntax(fail.ErrorMessage),
            _ => throw new ArgumentException("Unexpected case"),
        };
    }
}